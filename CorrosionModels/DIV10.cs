using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CorrosionModel
{
    public partial class MathCorrosionModel
    {
        public double FindMinEI(double[,,] EI)
        {
            double min = Plast(EI[0, 0, 0]);
            for (int i = 0; i < EI.GetLength(0); i++)
            {
                for (int j = 0; j < EI.GetLength(1); j++)
                {
                    for (int k = 0; k < EI.GetLength(2); k++)
                    {
                        if (Plast(EI[i, j, k]) < min) min = Plast(EI[i, j, k]);
                    }
                }
            }
            return min;
        }
    }
}
