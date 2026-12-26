using CorrosionModel;

namespace WPFPlateModel.Models
{
    public class InfoPlateModel
    {
        //todo: Убрать ненужные поля
        public InfoPlateModel(MathCorrosionModel plate)
        {
            H = (double[,])plate.H.Clone();
            Vol = (float)MathCorrosionModel.Volume(plate.H);
            W = (double[,])plate.WXY.Clone();
            DefInt = (double[,,])plate.DefInt.Clone();
            QL = (float)plate.QL;
            Q = (float)MathCorrosionModel.Load(plate.QTW, W);
            ProW = (float)MathCorrosionModel.Deflection(W, plate.N);
            MaxW = (float)plate.WXY[plate.N, plate.N];
            MaxTens = (float)plate.Plast(plate.MaxEI);
            MinTens = (float)plate.Plast(plate.MinEI);
            U = (double[,,])plate.U.Clone();
            V = (double[,,])plate.V.Clone();
            N = plate.N;
        }

        public double[,] H { get; set; }
        public float Vol { get; set; }
        public double[,] W { get; set; }
        public double[,,] DefInt { get; set; }
        public float Q { get; set; }
        public float QL { get; set; }
        public float MaxW { get; set; }
        public float ProW { get; set; }
        public float MaxTens { get; set; }
        public float MinTens { get; set; }
        public int N { get; set; }
        public double[,,] U { get; set; }
        public double[,,] V { get; set; }
    }
}
