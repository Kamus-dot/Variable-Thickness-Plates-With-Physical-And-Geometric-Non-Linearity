using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using static System.Math;

namespace CorrosionModel
{
    public partial class MathCorrosionModel
    {
        /// <summary>
        /// Рассчитывает физические свойства пластины при физической нелинейности
        /// </summary>
        /// <param name="SIG">Зависимость напряжения от деформации</param>
        /// <param name="omega">Коэффициент релаксации</param>
        public void PhysicalProperties(Func<double, double> SIG, double omega = 1)
        {
            int N1 = N + 1;
            int NT1 = NT + 1;

            double[] S1 = new double[NT1];
            double[] S2 = new double[NT1];
            double[] S3 = new double[NT1];
            double[] S4 = new double[NT1];
            double[] S5 = new double[NT1];
            double[] S6 = new double[NT1];
            double GOM = 3 * OMY;
            EMIN = EO;
            DeformationIntensivity();

            if (CorrosionModel == CorrosionModels.Gutman)
            {
                MaxAVG = 0;
                HMaxAVG = 0;
            }

            for (int I = 0; I < N1; I++)
            {
                int I1 = I + 1;

                for (int J = 0; J < N1; J++)
                {
                    int J1 = J + 1;

                    // Толщина 1-ого слоя
                    double HZ = H[I, J] / NT;

                    // Начальная координата 
                    double Z = -H[I, J] / 2;

                    double E; // - Модуль упругости  

                    for (int K = 0; K < NT1; K++)
                    {
                        // Деформация с учётом кривизны
                        double EI = DefInt[I, J, K];
                        double HP; // - Коэффициент Пуассона 
                        double G; // - Модуль сдвига

                        // Упругая область 
                        if (EI <= 1e-10)
                        {
                            G = SS / (3 * ES);
                        }
                        else
                        {
                            G = SIG(EI) / (3 * EI);
                        }

                        double GOK = GOM + G;

                        E = 3 * GOM * G / GOK;
                        E = (1 - omega) * Resilience[I, J, K] + omega * E;
                        Resilience[I, J, K] = E;
                        //HP = (GOM - 2 * G) / (2 * (2 * OMY + G));
                        double G_relax = E * GOM / (3.0 * GOM - E);
                        HP = (GOM - 2.0 * G_relax) / (2.0 * (3.0 * OMY + G_relax));

                        double R1 = E / (1 - Pow(HP, 2));
                        double R2 = E / (1 + HP);
                        if (CorrosionModel == CorrosionModels.Gutman && K == NT)
                        {
                            double SigmaX, SigmaY, AvgTens;
                            SigmaX = R1 * (EX[I, J, K] + HP * EY[I, J, K]);
                            SigmaY = R1 * (EY[I, J, K] + HP * EX[I, J, K]);
                            AvgTens = (SigmaX + SigmaY) / 3;
                            TENS_AVG[I, J] = AvgTens;
                            if (AvgTens > MaxAVG)
                            {
                                MaxAVG = AvgTens;
                                HMaxAVG = H[I, J];
                            }
                        }

                        S1[K] = R1;
                        S2[K] = R1 * HP;
                        S3[K] = R1 * Pow(Z, 2);
                        S4[K] = R1 * Pow(Z, 2) * HP;
                        S5[K] = R2 / 2;
                        S6[K] = R2 * Pow(Z, 2);
                        Z += HZ;
                        if (E < EMIN) EMIN = E;
                    }

                    A[I1, J1] = Integrate(S1, H[I, J], NT);
                    A_nu[I1, J1] = Integrate(S2, H[I, J], NT);
                    AZ[I1, J1] = Integrate(S3, H[I, J], NT);
                    AZ_nu[I1, J1] = Integrate(S4, H[I, J], NT);
                    B[I1, J1] = Integrate(S5, H[I, J], NT);
                    BZ[I1, J1] = Integrate(S6, H[I, J], NT);
                }
            }
            ExtrapolationTemplet(A);
            ExtrapolationTemplet(AZ);
            ExtrapolationTemplet(B);
            ExtrapolationTemplet(BZ);
            ExtrapolationTemplet(A_nu);
            ExtrapolationTemplet(AZ_nu);
        }
        /// <summary>
        /// Рассчитывает физические свойства пластины при физической линейности
        /// </summary>
        public void PhysicalProperties()
        {
            int N1 = N + 1;
            for (int I = 0; I < N1; I++)
            {
                int I1 = I + 1;
                for (int J = 0; J < N1; J++)
                {
                    int J1 = J + 1;
                    for (int K = 0; K < NT + 1; K++) { Resilience[I, J, K] = EO; }

                    double h_tilde = (Pow(H[I, J], 3)) / 12.0;

                    A[I1, J1] = H[I, J] * EO / (1.0 - Pow(HUO, 2));
                    A_nu[I1, J1] = H[I, J] * EO * HUO / (1.0 - Pow(HUO, 2));
                    AZ[I1, J1] = h_tilde * EO / (1.0 - Pow(HUO, 2));
                    AZ_nu[I1, J1] = h_tilde * EO * HUO / (1.0 - Pow(HUO, 2));
                    B[I1, J1] = H[I, J] * EO / (2.0 * (1.0 + HUO));
                    BZ[I1, J1] = h_tilde * EO / (1.0 + HUO);
                }
            }
            EMIN = EO;
            ExtrapolationTemplet(A);
            ExtrapolationTemplet(AZ);
            ExtrapolationTemplet(B);
            ExtrapolationTemplet(BZ);
            ExtrapolationTemplet(A_nu);
            ExtrapolationTemplet(AZ_nu);
        }
    }
}

