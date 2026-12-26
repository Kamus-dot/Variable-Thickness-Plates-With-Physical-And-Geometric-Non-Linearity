using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CorrosionModel
{
    public partial class MathCorrosionModel
    {
        public void ExtrapolationTemplet(double[,] M)
        {
            int N_1 = N - 1;
            int N2 = N + 2;
            int N3 = N + 3;
            int N4 = N + 4;

            for (int i = 0; i < N4; i++)
            {
                M[i, 0] = 2 * M[i, 2] - M[i, 1];
                M[i, N2] = M[i, N];
                M[i, N3] = M[i, N_1];
            }
            for (int i = 0; i < N4; i++)
            {
                M[0, i] = 2 * M[2, i] - M[1, i];
                M[N2, i] = M[N, i];
                M[N3, i] = M[N_1, i];
            }
        }
    }
}
