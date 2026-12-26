using CorrosionModel;
public class Program
{
    // Точка входа программы.
    public static void Main()
    {
        //MathCorrosionModel model = new()
        //{
        //    N = 16,
        //    NT = 8,
        //    NM = 3,
        //    EPSP = 0.01,
        //    EPSV = 0.01,

        //    EO = 2.56,
        //    HUO = 0.28,
        //    OMY = 1.94,
        //    ES = 0.69,
        //    SS = 2.07,
        //    K = 0.0089,
        //    TensileStrength = 2.68,

        //    JF = false,
        //    IL = false,

        //    Lambda = 1,
        //    H0 = 0.749,

        //    QP0 = 0.1,
        //    QPE = 10,
        //    DQP = 0.2,

        //    QL0 = 0.1,
        //    QLE = 1.2,
        //    DQL = 0.1,

        //    LoadType = MathCorrosionModel.IPL.Transverse,
        //    ICON = 4,
        //    QK = 1,
        //    G1 = 0.57,

        //    CorrosionModel = MathCorrosionModel.CorrosionModels.Dolinskyi,
        //    Delta_t = 0.1,
        //    TimeLimit = 2,
        //};
        //model.Start();
        //model.Cycle(model.Plast);
        Test();
        Console.WriteLine("Program completed.");
    }

    public static void Test()
    {
        using var file = new FileStream("FixResult.txt", FileMode.Create);
        var stream = new StreamWriter(file);
        for (int q = 0; q <= 10; q++)
        {
            for (int i = 4; i <= 32; i += 4)
            {
                MathCorrosionModel m = new();
                MathCorrosionModel model = new()
                {
                    NT = 8,
                    QL0 = 0.2,
                    DQL = 0.1,
                    DQP = 0.1,
                    LoadType = MathCorrosionModel.IPL.Transverse,

                    K = 0.0089,
                    Lambda = 0.2 + q * 0.2
                };
                stream.WriteLine($"Состояние пластины при Lambda = {model.Lambda}:");
                model.N = i;
                model.ICON = i / 2;

                model.Start();

                try
                {
                    m = model.Cycle(model.Plast);
                }
                catch (Exception ex)
                {
                    stream.WriteLine($"Ошибка при N = {model.N}, ICON = {model.ICON}:");
                    //Console.WriteLine(ex.Message + ", выведена последняя устойчивая версия");
                    stream.WriteLine(ex.Message);
                    continue;
                    //else m = model;
                }
                stream.WriteLine($"Время: {model.Time}");
                stream.WriteLine($"Размерность: N = {model.N}, ICON = {model.ICON}");
                stream.WriteLine($"Нагрузка: Q = {model.Q}, QL = {model.QL}");
                stream.WriteLine($"Объём: Volume = {MathCorrosionModel.Volume(model.H)}");
                stream.WriteLine($"Прогиб в центре: W = {model.WXY[model.N, model.N]}");
                stream.WriteLine($"Прогиб по плану: W_pro = {MathCorrosionModel.Deflection(model.WXY, model.N)}");
                stream.WriteLine();
                Console.WriteLine($"Закончено: {model.Lambda} - {model.N}, {model.ICON}");
            }
            stream.WriteLine();
        }
    }
}