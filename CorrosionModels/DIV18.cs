using static System.Math;

namespace CorrosionModel
{
    public partial class MathCorrosionModel
    {
        /// <summary>
        /// Метод для вычисления интенсивности деформации и перемещений
        /// </summary>
        /// <param name="flag">Вычислять перемещения (true - да, false - нет)</param>
        public void DeformationIntensivity(bool flag = false)
        {
            int N1 = N + 1;
            int N2 = N + 2;
            int N3 = N + 3;
            double[,] W = new double[N3, N3];
            double[,] F = new double[N3, N3];
            int NT1 = NT + 1;
            double Lambda2 = Pow(Lambda, 2);

            MaxEI = 0;
            HMaxEI = 0;

            for (int i = 0; i < N1; i++)
            {
                int I1 = i + 1;
                for (int j = 0; j < N1; j++)
                {
                    int J1 = j + 1;
                    W[I1, J1] = WXY[i, j];
                    F[I1, J1] = FXY[i, j];
                }
            }
            for (int j = 1; j < N2; j++)
            {
                W[0, j] = G[1] * W[2, j];
                W[N2, j] = W[N, j];
                F[0, j] = GF[1] * F[2, j];
                F[N2, j] = F[N, j];
            }
            for (int i = 0; i < N3; i++)
            {
                W[i, 0] = G[0] * W[i, 2];
                W[i, N2] = W[i, N];
                F[i, 0] = GF[0] * F[i, 2];
                F[i, N2] = F[i, N];
            }

            double[,] MembX = new double[N1, N1];
            double[,] MembY = new double[N1, N1];
            for (int I = 0; I < N1; I++)
            {
                int I1 = I + 1;
                int I2 = I + 2;

                for (int J = 0; J < N1; J++)
                {
                    int J1 = J + 1;
                    int J2 = J + 2;

                    double D2X = (W[I2, J1] - 2 * W[I1, J1] + W[I, J1]) / V2;
                    double D2Y = Lambda2 * (W[I1, J2] - 2 * W[I1, J1] + W[I1, J]) / V2;
                    double D2XY = Lambda * (W[I2, J2] - W[I2, J] - W[I, J2] + W[I, J]) / (4 * V2);

                    double D2PHIX = (Corrosion[I2, J1] - 2 * Corrosion[I1, J1] + Corrosion[I, J1]) / V2;
                    double D2PHIY = Lambda2 * (Corrosion[I1, J2] - 2 * Corrosion[I1, J1] + Corrosion[I1, J]) / V2;
                    double D2PHIXY = Lambda * (Corrosion[I2, J2] - Corrosion[I2, J] - Corrosion[I, J2] +
                        Corrosion[I, J]) / (4 * V2);

                    double Nx = Lambda2 * ((F[I1, J2] - 2 * F[I1, J1] + F[I1, J]) / V2) - QL * QK;
                    double Ny = (F[I2, J1] - 2 * F[I1, J1] + F[I, J1]) / V2 - QL;
                    double D2FXY = -Lambda * (F[I2, J2] - F[I2, J] - F[I, J2] + F[I, J]) / (4 * V2);

                    double A_tilde = 1 / (Pow(A[I1, J1], 2) - Pow(A_nu[I1, J1], 2));

                    // Вычисление безразмерных деформаций
                    double EX_Memb = A_tilde * (A[I1, J1] * Nx - A_nu[I1, J1] * Ny);
                    double EY_Memb = A_tilde * (A[I1, J1] * Ny - A_nu[I1, J1] * Nx);
                    double EXY_Memb = D2FXY / B[I1, J1];
                    if (flag)
                    {
                        MembX[I, J] = EX_Memb;
                        MembY[I, J] = EY_Memb;
                    }
                    // Толщина 1-ого слоя
                    double HZ = H[I, J] / NT;

                    // Начальная координата 
                    double Z = -H[I, J] / 2;

                    double EX, EY, EXY;
                    for (int K = 0; K < NT1; K++)
                    {
                        //Деформация с учётом кривизны
                        //EX = EX_Memb - Z * (D2X - 0.5 * D2PHIX);
                        //EY = EY_Memb - Z * (D2Y - 0.5 * D2PHIY);
                        //EXY = -2 * Z * (D2XY - 0.5 * D2PHIXY) + EXY_Memb;
                        EX = EX_Memb - Z * (D2X);
                        EY = EY_Memb - Z * (D2Y);
                        EXY = -2 * Z * (D2XY) + EXY_Memb;
                        this.EX[I, J, K] = EX;
                        this.EY[I, J, K] = EY;
                        this.EXY[I, J, K] = EXY;

                        // Интенсивность деформаций
                        double EI = 2 * Sqrt((Pow((EX), 2) + Pow((EY), 2) + EX * EY
                            + Pow(EXY, 2) / 4) / 3);
                        DefInt[I, J, K] = EI;
                        if (EI > MaxEI)
                        {
                            MaxEI = EI;
                            HMaxEI = H[I, J];
                            MaxI = I;
                            MaxJ = J;
                            MaxK = K;
                        }
                        Z += HZ;
                    }
                }
            }
            if (flag)
            {
                double step = 1.0 / (2.0 * N);
                double[,] du_dx = new double[N1, N1];
                double[,] dv_dy = new double[N1, N1];
                double[,] u_mid = new double[N1, N1];
                double[,] v_mid = new double[N1, N1];

                for (int I = 0; I < N1; I++)
                {
                    int I1 = I + 1, I2 = I + 2;
                    for (int J = 0; J < N1; J++)
                    {
                        int J1 = J + 1, J2 = J + 2;
                        double D1X = (W[I2, J1] - W[I, J1]) * N;
                        double D1Y = Lambda * (W[I1, J2] - W[I1, J]) * N;

                        du_dx[I, J] = IL ? MembX[I, J] : MembX[I, J] - 0.5 * D1X * D1X;
                        dv_dy[I, J] = IL ? MembY[I, J] : MembY[I, J] - 0.5 * D1Y * D1Y;
                    }
                }

                for (int J = 0; J < N1; J++)
                {
                    u_mid[N, J] = 0.0;
                    for (int I = N - 1; I >= 0; I--)
                        u_mid[I, J] = u_mid[I + 1, J] - 0.5 * (du_dx[I, J] + du_dx[I + 1, J]) * step;
                }

                for (int I = 0; I < N1; I++)
                {
                    v_mid[I, N] = 0.0;
                    for (int J = N - 1; J >= 0; J--)
                        v_mid[I, J] = v_mid[I, J + 1] - 0.5 * (dv_dy[I, J] + dv_dy[I, J + 1]) * (step / Lambda);
                }


                for (int I = 0; I < N1; I++)
                {
                    int I1 = I + 1, I2 = I + 2;
                    for (int J = 0; J < N1; J++)
                    {
                        int J1 = J + 1, J2 = J + 2;
                        double D1X = (W[I2, J1] - W[I, J1]) * N;
                        double D1Y = Lambda * (W[I1, J2] - W[I1, J]) * N;
                        double D1PHIX = (Corrosion[I2, J1] - Corrosion[I, J1]) * N;
                        double D1PHIY = Lambda * (Corrosion[I1, J2] - Corrosion[I1, J]) * N;

                        double Z_bot = -H[I, J] / 2.0;
                        double Z_top = H[I, J] / 2.0;

                        U[I, J, 0] = (u_mid[I, J] - Z_bot * (D1X - 0.5 * D1PHIX));
                        V[I, J, 0] = (v_mid[I, J] - Z_bot * (D1Y - 0.5 * D1PHIY));

                        U[I, J, 1] = (u_mid[I, J] - Z_top * (D1X - 0.5 * D1PHIX));
                        V[I, J, 1] = (v_mid[I, J] - Z_top * (D1Y - 0.5 * D1PHIY));
                    }
                }
            }
        }
    }
}