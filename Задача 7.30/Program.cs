
using System;
class Program
{
    static void Main()
    {
        Console.Write("Введите n: ");
        int n = int.Parse(Console.ReadLine());


        double h = 0;

        for (int i = 1; i <= n; i++)
        {
            Console.Write($"predmet {i}: ");
            h += double.Parse(Console.ReadLine());
        }

        double e = h / n;
        Console.WriteLine($"{e:F2}");
    }
}