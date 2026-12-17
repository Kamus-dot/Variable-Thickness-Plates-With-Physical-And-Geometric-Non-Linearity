using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CorrosionModel
{
    public partial class MathCorrosionModel
    {
        /// <summary>
        /// Объём пластины
        /// </summary>
        /// <param name="H">Матрица толщин</param>
        /// <returns></returns>
        public static double Volume(double[,] H)
        {
            int M = H.GetLength(0);
            double[] S1 = new double[M];
            double[] S2 = new double[M];
            double C = 1;
            for (int I = 0; I < M; I++)
            {
                for (int J = 0; J < M; J++)
                {
                    S1[J] = H[I, J];
                }
                S2[I] = Integrate(S1, C, M - 1);
            }
            return Integrate(S2, C, M - 1);
        }
        /// <summary>
        /// Функционал нагрузки
        /// </summary>
        /// <param name="Q">Поперечная нагрузка</param>
        /// <param name="W">Прогиб</param>
        /// <returns></returns>
        /// <exception cref="ArgumentOutOfRangeException"></exception>
        public static double Load(double[,] Q, double[,] W)
        {

            int M = W.GetLength(0);
            double[] S1 = new double[M];
            double[] S2 = new double[M];
            double C = 1;
            for (int I = 0; I < M; I++)
            {
                for (int J = 0; J < M; J++)
                {
                    S1[J] = Q[I, J] * W[I, J];
                }
                S2[I] = Integrate(S1, C, M - 1);
            }
            return Integrate(S2, C, M - 1);
        }
    }
}
