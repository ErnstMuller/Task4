using System;


class Program
{
    static void Main()
    {
        Console.Write("Введите значение x: ");
        double x = Convert.ToDouble(Console.ReadLine());

        double result = CalculateFunction(x);
        Console.WriteLine($"f({x}) = {result}");
    }

    static double CalculateFunction(double x)
    {
        double sinX = Math.Sin(x);
        double sin2X = Math.Sin(2 * x);
        double sin3X = Math.Sin(3 * x);
        double sin4X = Math.Sin(4 * x);

        double product = sinX * sin2X * sin3X * sin4X;

        if (product < 0)
        {
            Console.WriteLine("Внимание: подкоренное выражение отрицательное, возвращен 0");
            return 0;
        }
        
        return Math.Sqrt(product);
    }
}