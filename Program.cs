using System;
using System.Globalization;
using static System.Runtime.InteropServices.JavaScript.JSType;

class Program
{
    static double functie(double x)
    {
        return 3 * Math.Pow(x, 2) + 2 * x + 1;
    }

    static double functie1(double x)
    {
        return Math.Exp(x) - Math.Sin(2 * x);
    }

    static double functie2(double x)
    {
        return Math.Exp((-1 / 9.0) * x) * Math.Sin(x);
    }

    static double read(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string input = Console.ReadLine();
            if (double.TryParse(input, NumberStyles.Float, CultureInfo.InvariantCulture, out double value))
            {
                return value;
            }
            else
            {
                Console.WriteLine("Introduceti un numar valid");
            }
        }
    }

    static double Fibonacci(Func<double, double> F, double a, double b, double epsilon)
    {
        int[] fib = new int[46];
        fib[0] = 1;
        fib[1] = 1;
        for (int i = 2; i < 46; i++)
            fib[i] = fib[i - 1] + fib[i - 2];

        int n = 3;
        while (n < 45 && fib[n] < (b - a) / epsilon)
            n++;

        double x1 = a + ((double)fib[n - 2] / fib[n]) * (b - a);
        double x2 = a + ((double)fib[n - 1] / fib[n]) * (b - a);

        double f1 = F(x1), f2 = F(x2);

        for (int m = n; m > 2; m--)
        {
            if (f1 > f2)
            {
                a = x1;
                x1 = x2; f1 = f2;
                x2 = a + (double)fib[m - 2] / fib[m - 1] * (b - a);
                f2 = F(x2);
            }
            else
            {
                b = x2;
                x2 = x1; f2 = f1;
                x1 = a + (double)fib[m - 3] / fib[m - 1] * (b - a);
                f1 = F(x1);
            }
        }

        double mijloc = (a + b) / 2;
        if (F(mijloc) > F(mijloc + epsilon / 10))
            a = mijloc;
        else
            b = mijloc + epsilon / 10;

        return (a + b) / 2;
    }

    static void Main()
    {
        Console.WriteLine("0) 3x^2 + 2x + 1");
        Console.WriteLine("1) e^x - sin(2x), pe [-1, 1]");
        Console.WriteLine("2) e^(-x/9) * sin(x), pe [-3, 1]");
        double optiune = read("Optiunea: ");


        Func<double, double> F;
        double a, b;

        if (optiune == 0)
        {
            F = functie;
            a = read("a = ");
            b = read("b = ");
        }
        else if (optiune == 1)
        {
            F = functie1;
            a = -1;
            b = 1;
        }
        else if (optiune == 2)
        {
            F = functie2;
            a = -3;
            b = 1;
        }
        else
        {
            Console.WriteLine("Optiune invalida.");
            return;
        }

        double eps = read("eps = ");
        if (a >= b || eps <= 0)
        {
            Console.WriteLine("Trebuie a < b si eps > 0.");
            return;
        }

        double xMin = Fibonacci(F, a, b, eps);
        Console.WriteLine($"x minim = {xMin:F5}");
        Console.WriteLine($"f minim = {F(xMin):F5}");

    }

}