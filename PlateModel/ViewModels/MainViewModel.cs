using CommunityToolkit.Mvvm.ComponentModel;
using CorrosionModel;
using HelixToolkit;
using HelixToolkit.Geometry;
using HelixToolkit.Maths;
using HelixToolkit.SharpDX;
using HelixToolkit.Wpf.SharpDX;
using System.IO;
using System.Numerics;
using System.Windows;
using WPFPlateModel.Models;
using Color = System.Windows.Media.Color;
using Colors = System.Windows.Media.Colors;
using MeshGeometry3D = HelixToolkit.SharpDX.MeshGeometry3D;
using Transform3D = System.Windows.Media.Media3D.Transform3D;
using Vector3D = System.Windows.Media.Media3D.Vector3D;
using System.Threading.Channels;
using WPFPlateModel.Helpers;
using static WPFPlateModel.PlateStateStorage;
using System.Windows.Documents;

namespace WPFPlateModel.ViewModels
{
    public partial class MainViewModel : ObservableObject
    {
        [ObservableProperty]
        public PlateStateStorage plateStateStorage;

        private readonly PlateModel _plate;

        [ObservableProperty]
        private HelixToolkit.Wpf.SharpDX.Camera? camera;

        [ObservableProperty]
        private IEffectsManager? effectsManager;

        [ObservableProperty]
        private MeshGeometry3D model;

        [ObservableProperty]
        private Transform3D modelTransform;

        [ObservableProperty]
        private Vector3D directionalLightDirection;

        [ObservableProperty]
        private Color directionalLightColor;

        [ObservableProperty]
        private Color ambientLightColor;

        [ObservableProperty]
        private Vector3D upDirection = new(0, 1, 0);

        [ObservableProperty]
        Dictionary<double, InfoPlateModel> dict = new Dictionary<double, InfoPlateModel>();

        public LineGeometry3D AxisModel { get; }

        [ObservableProperty]
        private HelixToolkit.Wpf.SharpDX.Material modelMaterial;
        public HelixToolkit.Wpf.SharpDX.Material AxisModelMaterial { get; }

        public double Limit { get; set; }

        public readonly int N;
        public readonly float H0;
        public readonly float Min;

        public NotifyTaskCompletion<bool> ExecutionTask { get; set; }

        public Color SlideColor { get; set; }

        public Stream? BackgroundTexture { get; }
        public MainViewModel(PlateModel plate, PlateStateStorage stateStorage)
        {
            plate.Start();
            _plate = plate;
            plateStateStorage = stateStorage;

            var channel = Channel.CreateUnbounded<State>();

            ExecutionTask = new NotifyTaskCompletion<bool>(GetDataAsync(channel));

            Limit = plate.TensileStrength;
            N = plate.N;
            H0 = (float)plate.H0;
            Min = (float)plate.Plast(plate.MinEI);

            effectsManager = new DefaultEffectsManager();


            // Камера
            Camera = new PerspectiveCamera()
            {
                Position = new System.Windows.Media.Media3D.Point3D(0, 0, 10),
                LookDirection = new System.Windows.Media.Media3D.Vector3D(0, 0, -10),
                UpDirection = new System.Windows.Media.Media3D.Vector3D(0, 1, 0)
            };

            // Axis 
            var lineBuilder = new LineBuilder();
            lineBuilder.AddLine(Vector3.Zero, Vector3.UnitX * 1.5f);
            lineBuilder.AddLine(Vector3.Zero, Vector3.UnitY * 1.5f);
            lineBuilder.AddLine(Vector3.Zero, Vector3.UnitZ * 1.5f);
            AxisModel = lineBuilder.ToLineGeometry3D();
            AxisModel.Colors = AxisModel.Positions is null ? null : new Color4Collection(AxisModel.Positions.Count)
            {
            Colors.Red.ToColor4(),
            Colors.Red.ToColor4(),
            Colors.Green.ToColor4(),
            Colors.Green.ToColor4(),
            Colors.Blue.ToColor4(),
            Colors.Blue.ToColor4()
            };
            AxisModelMaterial = new LineArrowHeadMaterial()
            {
                Color = Colors.White,
                ArrowSize = 0.05
            };

            var palette = Enumerable.Range(0, 12)
                         .Select(i => GetHeatMapColor(i / 11f))
                         .ToList();

            model = ModelMeshSetUp(new InfoPlateModel(plate));

            modelMaterial = new ColorStripeMaterial
            {
                ColorStripeX = palette,
                ColorStripeXEnabled = true,
                ColorStripeYEnabled = false,
                DiffuseColor = Colors.White.ToColor4(),
            };

            //modelMaterial = new PBRMaterial
            //{
            //    AlbedoColor = Colors.DarkOrange.ToColor4(),
            //    MetallicFactor = 0.5,
            //    RoughnessFactor = 0.5,
            //    EnableAutoTangent = true,
            //};
            //model.IsDynamic = true;
            //modelTransform = new Media3D.TranslateTransform3D(0, 0, 0);
        }


        /// <summary>
        /// Постороение модели типа MeshGeometry3D
        /// </summary>
        private MeshGeometry3D ModelMeshSetUp(InfoPlateModel plate)
        {
            var meshBuilder = new MeshBuilder(false, true, true);
            int N2 = 2 * N;
            int N21 = N2 + 1;
            float _H0_Div2 = -H0 / 2.0f;
            float Step = 1.0f / N2;
            FastList<Vector3> upPos = [];
            FastList<Vector3> dnPos = [];
            FastList<Vector2> upTextCoords = [];
            FastList<Vector2> dnTextCoords = [];
            try
            {
                for (int i = 0; i < N21; i++)
                {
                    for (int j = 0; j < N21; j++)
                    {
                        upPos.Add(VectorBuild(i, j, 1));
                        dnPos.Add(VectorBuild(i, j, 0));
                        upTextCoords.Add(new Vector2(ColorCoeffiсient(i, j, 1), 0f));
                        dnTextCoords.Add(new Vector2(ColorCoeffiсient(i, j, 0), 0f));
                    }
                }
                meshBuilder.TextureCoordinates.AddAll(upTextCoords);
                meshBuilder.TextureCoordinates.AddAll(dnTextCoords);
                // Верхняя грань
                for (int i = 0; i < upPos.Count; i++)
                {
                    meshBuilder.Positions.Add(upPos[i]);
                }

                int limitUp = meshBuilder.Positions.Count;
                int limit = limitUp - N21;

                for (int i = 0; i < limit; i++)
                {
                    if (!(i % N21 == 0))
                    {
                        meshBuilder.TriangleIndices.Add(i);
                        meshBuilder.TriangleIndices.Add(i + N2);
                        meshBuilder.TriangleIndices.Add(i + N21);
                    }

                    if (!((i + 1) % N21 == 0))
                    {
                        meshBuilder.TriangleIndices.Add(i + N21);
                        meshBuilder.TriangleIndices.Add(i + 1);
                        meshBuilder.TriangleIndices.Add(i);
                    }
                }

                // Нижняя грань
                for (int i = 0; i < dnPos.Count; i++)
                {
                    meshBuilder.Positions.Add(dnPos[i]);
                }
                int limitDn = meshBuilder.Positions.Count;
                limit = limitDn - N21;

                for (int i = limitUp; i < limit; i++)
                {

                    if (!((i + 1) % N21 == 0))
                    {
                        meshBuilder.TriangleIndices.Add(i);
                        meshBuilder.TriangleIndices.Add(i + 1);
                        meshBuilder.TriangleIndices.Add(i + N21);
                    }

                    if (!(i % N21 == 0))
                    {
                        meshBuilder.TriangleIndices.Add(i + N21);
                        meshBuilder.TriangleIndices.Add(i + N2);
                        meshBuilder.TriangleIndices.Add(i);
                    }
                }
                // Боковые грани
                for (int i = 0; i < N2; i++)
                {
                    int i1 = i + 1;
                    meshBuilder.TriangleIndices.Add(i);
                    meshBuilder.TriangleIndices.Add(i1);
                    meshBuilder.TriangleIndices.Add(i + limitUp);

                    meshBuilder.TriangleIndices.Add(i1);
                    meshBuilder.TriangleIndices.Add(i1 + limitUp);
                    meshBuilder.TriangleIndices.Add(i + limitUp);

                    meshBuilder.TriangleIndices.Add(limitUp - i1);
                    meshBuilder.TriangleIndices.Add(limitDn - i - 2);
                    meshBuilder.TriangleIndices.Add(limitDn - i1);

                    meshBuilder.TriangleIndices.Add(limitUp - i1);
                    meshBuilder.TriangleIndices.Add(limitUp - i - 2);
                    meshBuilder.TriangleIndices.Add(limitDn - i - 2);

                    meshBuilder.TriangleIndices.Add(i * N21 + limitUp);
                    meshBuilder.TriangleIndices.Add(i1 * N21);
                    meshBuilder.TriangleIndices.Add(i * N21);

                    meshBuilder.TriangleIndices.Add(i * N21 + limitUp);
                    meshBuilder.TriangleIndices.Add(i1 * N21 + limitUp);
                    meshBuilder.TriangleIndices.Add(i1 * N21);

                    meshBuilder.TriangleIndices.Add(N2 + i1 * N21);
                    meshBuilder.TriangleIndices.Add(N2 + i * N21 + limitUp);
                    meshBuilder.TriangleIndices.Add(N2 + i * N21);

                    meshBuilder.TriangleIndices.Add(N2 + i1 * N21);
                    meshBuilder.TriangleIndices.Add(N2 + i1 * N21 + limitUp);
                    meshBuilder.TriangleIndices.Add(N2 + i * N21 + limitUp);
                }
            }
            catch (Exception e)
            {
                MessageBox.Show(e.Message);
                throw;
            }
            var mesh = meshBuilder.ToMeshGeometry3D();
            mesh.UpdateTextureCoordinates();
            mesh.UpdateNormals();
            return mesh;

            Vector3 VectorBuild(int i, int j, int z)
            {
                int i_flag = i < N ? 1 : -1;
                int j_flag = j < N ? 1 : -1;

                float SI = i * Step;
                float SJ = j * Step;

                if (i_flag < 0) i = N2 - i;
                if (j_flag < 0) j = N2 - j;

                return new Vector3(SI + Step * (float)plate.U[i, j, z],
                    SJ + Step * (float)plate.V[i, j, z],
                    z * (float)plate.H[i, j] + _H0_Div2 - (float)plate.W[i, j]);
            }

            float ColorCoeffiсient(int i, int j, int z)
            {
                int N2 = 2 * N;
                if (i > N) i = N2 - i;
                if (j > N) j = N2 - j;

                return (float)((_plate.Plast(plate.DefInt[i, j, z]) - Min) / Limit);
            }
        }

        /// <summary>
        /// Инженерная тепловая палитра (Jet): 0.0 = Синий (мин), 0.5 = Зеленый, 1.0 = Красный (макс)
        /// </summary>
        private static Color4 GetHeatMapColor(float t)
        {
            t = Math.Clamp(t, 0f, 1f);

            float r = Math.Clamp(1.5f - Math.Abs(4f * t - 3f), 0f, 1f);
            float g = Math.Clamp(1.5f - Math.Abs(4f * t - 2f), 0f, 1f);
            float b = Math.Clamp(1.5f - Math.Abs(4f * t - 1f), 0f, 1f);

            return new Color4(r, g, b, 1.0f);
        }

        public async Task<bool> GetDataAsync(Channel<State> channel)
        {

            Task producer = ProduceDataAsync(channel.Writer);
            Task consumer = ConsumeDataAsync(channel.Reader);

            await Task.WhenAll(producer, consumer);

            MessageBox.Show("Nailed it!!!");

            return true;
            
            async Task ProduceDataAsync(ChannelWriter<State> writer)
            {
                try
                {
                    await foreach ((double a, MathCorrosionModel b) in _plate.CollectionCycleAsync(_plate.Plast))
                    {
                        State state = new(a, new InfoPlateModel(b));
                        writer.TryWrite(state);
                    }
                }
                catch (Exception e)
                {
                    MessageBox.Show(e.Message);
                }
                finally
                {
                    writer.TryComplete();
                }
            }

            async Task ConsumeDataAsync(ChannelReader<State> reader)
            {
                await foreach (var item in reader.ReadAllAsync())
                {
                    Dict.Add(item.Time, item.InfoPlate);
                }
            }
        }
    }
}


