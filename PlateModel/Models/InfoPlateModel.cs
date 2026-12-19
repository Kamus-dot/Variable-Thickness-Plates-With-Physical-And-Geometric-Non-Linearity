using CorrosionModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WPFPlateModel.Models
{
    public class InfoPlateModel
    {
        public InfoPlateModel(MathCorrosionModel plate)
        {
            H = (double[,])plate.H.Clone();
            Vol = MathCorrosionModel.Volume(plate.H);
            W = (double[,])plate.WXY.Clone();
            DefInt = (double[,,])plate.DefInt.Clone();
            QL = plate.QL;
            Q = MathCorrosionModel.Load(plate.QTW, W);
            ProW = MathCorrosionModel.Deflection(W, plate.N);
            MaxW = plate.WXY[plate.N, plate.N];
            MaxTens = plate.Plast(plate.MaxEI);
            MinTens = plate.Plast(plate.MinEI);
            U = (double[,,])plate.U.Clone();
            V = (double[,,])plate.V.Clone();
            H0 = plate.H0;
        }

        public double[,] H { get; set; }
        public double Vol { get; set; }
        public double[,] W { get; set; }
        public double[,,] DefInt { get; set; }
        public double Q { get; set; }
        public double QL { get; set; }
        public double MaxW { get; set; }
        public double ProW { get; set; }
        public double MaxTens { get; set; }
        public double MinTens { get; set; }
        public double H0 { get; set; }
        public double[,,] U { get; set; }
        public double[,,] V { get; set; }
    }
}
