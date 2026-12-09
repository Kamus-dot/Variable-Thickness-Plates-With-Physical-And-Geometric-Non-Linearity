using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Intrinsics.Arm;
using System.Text;
using System.Threading.Tasks;

namespace CorrosionModel
{
    public partial class MathCorrosionModel
    {
        /// <summary>
        /// Начальная нагрузка пластины
        /// <para>(Рассматривается случай, когда нагрузка не меняет своего направления
        /// во время всего итерационного процесса)</para>
        /// </summary>
        public virtual void StartLoad()
        {
            PhysicalProperties();
            QL = QL0;
            Q = QP0 == 0 ? DQP : QP0;

            TempQ(ICON);

            Varite();
            if (!JF) Param();
            else if (!IL) Var();
            DeformationIntesivity();
            Console.WriteLine($"Максимальная интенсивность деформации = {MaxEI}");
            Console.WriteLine($"Поперечная нагрузка = {Q}; Продольная нагрузка = {QL}; Прогиб в центре = {WXY[N, N]}");

            double PRO = Deflection(WXY, N);
            Console.WriteLine($"Прогиб по плану = {PRO}");

            SURFW();
            double VOL = Volume(H);

            Console.WriteLine($"Объём пластины = {VOL}");

            switch (LoadType)
            {
                case IPL.Transverse:
                do
                {
                    if (Math.Round(MaxEI, 3) >= (double)ES / 2) break;
                    Q += DQP;
                    TempQ(ICON);
                    CycleBuild();
                } while (Math.Abs(Q) <= Math.Abs(QPE));
                break;

                case IPL.Longitudinal:
                do
                {
                    if (Math.Round(MaxEI, 3) >= (double)ES / 2) break;
                    QL += DQL;
                    TempQ(ICON);
                    CycleBuild();
                } while (Math.Abs(QL) <= Math.Abs(QLE));
                break;

                case IPL.Both:
                do
                {
                    if (Math.Round(MaxEI, 3) >= (double)ES / 2) break;
                    Q += DQP;
                    QL += DQL;
                    TempQ(ICON);
                    CycleBuild();
                }
                while (Math.Abs(QL) <= Math.Abs(QLE) || Math.Abs(Q) <= Math.Abs(QPE));
                break;
            }
            MinEI = FindMinEI(DefInt);
        }
    }
}
