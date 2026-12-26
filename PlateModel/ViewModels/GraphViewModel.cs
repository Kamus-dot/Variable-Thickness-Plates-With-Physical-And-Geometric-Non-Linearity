using CommunityToolkit.Mvvm.ComponentModel;
using OxyPlot.Axes;
using OxyPlot.Legends;
using OxyPlot.Series;
using OxyPlot;

namespace WPFPlateModel.ViewModels
{
    public partial class GraphViewModel : ObservableObject
    {
        [ObservableProperty]
        private PlotModel graphModel;

        private readonly PlateStateStorage _plateStateStorage;

        [ObservableProperty]
        private string title;
        public GraphViewModel(string parameter, PlateStateStorage plateStateStorage)
        {
            _plateStateStorage = plateStateStorage;
            var model = new PlotModel();
            // 1. Настраиваем оси (с сеткой)
            var bottomAxis = new LinearAxis
            {
                Position = AxisPosition.Bottom,
                MajorGridlineStyle = LineStyle.Solid,
                MinorGridlineStyle = LineStyle.Dot
            };

            var leftAxis = new LinearAxis
            {
                Position = AxisPosition.Left,
                MajorGridlineStyle = LineStyle.Solid,
                MinorGridlineStyle = LineStyle.Dot
            };

            // 2. Настраиваем легенду (Новый стандарт OxyPlot 2.1+)
            model.Legends.Add(new Legend
            {
                LegendPosition = LegendPosition.TopLeft,
                LegendPlacement = LegendPlacement.Inside,
                LegendBackground = OxyColor.FromAColor(220, OxyColors.White),
                LegendBorder = OxyColors.Gray
            });

            // 3. Создаем серию данных (линию)
            var series = new LineSeries
            {
                Color = OxyColors.RoyalBlue,
                StrokeThickness = 2,
                MarkerType = MarkerType.Circle,
                MarkerSize = 4,
                MarkerFill = OxyColors.White,
                MarkerStroke = OxyColors.RoyalBlue
            };

            switch (parameter)
            {
                case "Deflection":
                {
                    title = "График изменения прогиба пластины в центральной точке";
                    leftAxis.Title = "Прогиб (мм)";
                    bottomAxis.Title = "Время (мес)";
                    model.Axes.Add(leftAxis);
                    model.Axes.Add(bottomAxis);

                    foreach (var pair in plateStateStorage.Dict)
                    {
                        series.Points.Add(new DataPoint(pair.Key, pair.Value.MaxW));
                    }

                    break;
                }
                case "ProDeflection":
                {
                    title = "График изменения прогиба пластины по плану";
                    leftAxis.Title = "Прогиб по плану (мм)";
                    bottomAxis.Title = "Время (мес)";
                    model.Axes.Add(leftAxis);
                    model.Axes.Add(bottomAxis);

                    foreach (var pair in plateStateStorage.Dict)
                    {
                        series.Points.Add(new DataPoint(pair.Key, pair.Value.ProW));
                    }

                    break;
                }
                case "Volume":
                {
                    title = "График изменения объёма пластины";
                    leftAxis.Title = "Объём";
                    bottomAxis.Title = "Время (мес)";
                    model.Axes.Add(leftAxis);
                    model.Axes.Add(bottomAxis);

                    foreach (var pair in plateStateStorage.Dict)
                    {
                        series.Points.Add(new DataPoint(pair.Key, pair.Value.Vol));
                    }

                    break;
                }
                case "Thickness":
                {
                    title = "График изменения толщины 1-ой четверти пластины на последнем этапе вдоль диагональной линии";
                    leftAxis.Title = "Толщина";
                    bottomAxis.Title = "xy";
                    model.Axes.Add(leftAxis);
                    model.Axes.Add(bottomAxis);

                    var last = plateStateStorage.Dict.Last().Value;
                    double step = 1 / (2.0 * last.N);

                    for (int i = 0; i < last.H.GetLength(0); i++)
                    {
                        series.Points.Add(new DataPoint(step*i, last.H[i, i]));
                    }

                    break;
                }
                case "DefInt":
                {
                    title = "График изменения напряжений 1-ой четверти внешнего слоя пластины на последнем этапе вдоль диагональной линии";
                    leftAxis.Title = "Интенсивность напряжения";
                    bottomAxis.Title = "xy";
                    model.Axes.Add(leftAxis);
                    model.Axes.Add(bottomAxis);

                    var last = plateStateStorage.Dict.Last().Value;
                    double step = 1 / (2.0 * last.N);
                    int outer = last.DefInt.GetLength(2) - 1;

                    for (int i = 0; i < last.DefInt.GetLength(0); i++)
                    {
                        series.Points.Add(new DataPoint(step * i, last.DefInt[i, i, outer]));
                    }

                    break;
                }
            }

            model.Series.Add(series);
            graphModel = model;
        }
    }
}
