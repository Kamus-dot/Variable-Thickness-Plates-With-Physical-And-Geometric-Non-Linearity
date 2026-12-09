using CorrosionModel;
using System.Security.Cryptography.X509Certificates;
public class Program
{
    // Точка входа программы.
    public static void Main()
    {
        MathCorrosionModel m = new();
        MathCorrosionModel model = new()
        {
            N = 4,
            NT = 8,
            ICON = 2,
            QL0 = 0.5,
            DQL = 0.1,
            DQP = 0.1,
            LoadType = MathCorrosionModel.IPL.Transverse,
            //CorrosionModel = MathCorrosionModel.CorrosionModels.Gutman
        };
        model.Start();
        model.StartLoad();
        try
        {
            m = model.Cycle(model.Plast);
        }
        catch (Exception ex)
        {
            if (model.EmergencyStop)
            {
                Console.WriteLine(ex.Message + ", выведена последняя устойчивая версия");
                throw new Exception();
            }
            else m = model;
        }
        double[] x = new double[model.N + 1];
        double sum = 0;
        for (int i = 0; i < model.EY.GetLength(1); i++)
        {
            for (int j = 0; j < model.EY.GetLength(0); j++)
            {
                x[j] = model.V[i, j, 0];
                sum += x[j];
            }
            Console.WriteLine($"i={i}, z={0} (Integrate):" + MathCorrosionModel.Integrate(x, 0.5, model.N));
            Console.WriteLine($"i={i}, z={0} (Sum):" + sum);
            sum = 0;
        }
        Console.WriteLine();
        sum = 0;
        for (int i = 0; i < model.EY.GetLength(1); i++)
        {
            for (int j = 0; j < model.EY.GetLength(0); j++)
            {
                x[j] = model.V[i, j, 1];
                sum += x[j];
            }
            Console.WriteLine($"i={i}, z={model.NT} (Integrate):" + MathCorrosionModel.Integrate(x, 0.5, model.N));
            Console.WriteLine($"i={i}, z={model.NT} (sum):" + sum);
            sum = 0;
        }

        Console.WriteLine("Program completed.");
    }
}
