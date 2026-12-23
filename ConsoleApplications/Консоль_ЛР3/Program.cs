static double Angle(double x1, double y1, double x2, double y2)
{
    double cos = (x1 * x2 + y1 * y2) /
        (Math.Sqrt(x1 * x1 + y1 * y1) *
         Math.Sqrt(x2 * x2 + y2 * y2));

    double angle = Math.Acos(cos);

    return angle * 180 / Math.PI; // перевод из радиан в градусы
}
 
    Console.WriteLine("Введите количество векторов: ");
    int countVectors = int.Parse(Console.ReadLine());

    if (countVectors < 2)                                                                                                                   
    {
        Console.WriteLine("Необходимо ввести минимум 2 вектора.");
        return;
    }

    double[] x = new double[countVectors];
    double[] y = new double[countVectors];

    for (int i = 0; i < countVectors; i++)
    {
        Console.WriteLine($"Введите координату X вектора {i + 1}: ");
        x[i] = double.Parse(Console.ReadLine());
        Console.WriteLine($"Введите координату Y вектора {i + 1}:");
        y[i] = double.Parse(Console.ReadLine());

        if (x[i] == 0 && y[i] == 0)
        {
            Console.WriteLine("Нулевой вектор не допустим");
            return;
        }
    }
    Console.WriteLine("\nРезультаты вычислений:");

    for (int i = 0; i < countVectors - 1; i++)
    {
        double angle = Angle(x[i], y[i], x[i + 1], y[i + 1]);

        Console.WriteLine($"Угол между {i + 1}-м и {i + 2}-м векторами: {angle:F2} градусов");
    }

    Console.ReadKey();
