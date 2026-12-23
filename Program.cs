using System;

class Program
{
    static double functie(double x)
    {
        return 3 * Math.Pow(x, 2) + 2 * x + 1;
    }

    static void Main()
    {
        Console.Write("a = ");
        double a = double.Parse(Console.ReadLine());
        Console.Write("b = ");
        double b = double.Parse(Console.ReadLine());
        Console.Write("eps = ");
        double eps = double.Parse(Console.ReadLine());

        int[] fib = new int[46];
        fib[0] = 1;
        fib[1] = 1;
        for (int i = 2; i < 46; i++)
            fib[i] = fib[i - 1] + fib[i - 2];

        int n = 3;
        while (n < 45 && fib[n] < (b - a) / eps)
            n++;

        double x1 = a + ((double)fib[n - 2] / fib[n]) * (b - a);
        double x2 = a + ((double)fib[n - 1] / fib[n]) * (b - a);

        for (int m = n; m > 2; m--)
        {
            if (functie(x1) > functie(x2))
            {
                a = x1;
                x1 = x2;
                x2 = a + (double)fib[m - 2] / fib[m - 1] * (b - a);
            }
            else
            {
                b = x2;
                x2 = x1;
                x1 = a + (double)fib[m - 3] / fib[m - 1] * (b - a);
            }
        }

        double mijloc = (a + b) / 2;
        if (functie(mijloc) > functie(mijloc + eps / 10))
            a = mijloc;
        else
            b = mijloc + eps / 10;

        double xMin = (a + b) / 2;
        Console.WriteLine("x minim = " + xMin);
        Console.WriteLine("f minim = " + functie(xMin));
    }

}