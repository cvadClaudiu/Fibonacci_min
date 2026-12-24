using System;
using System.Globalization;
using T8;
using static System.Runtime.InteropServices.JavaScript.JSType;
using System.IO;
using System.Runtime.CompilerServices;

class Program
{
    static double functie1(double x)
    {
        return Math.Exp(x) - Math.Sin(2 * x);
    }

    static double functie2(double x)
    {
        return Math.Exp((-1 / 9.0) * x) * Math.Sin(x);
    }

    static double readOption(string prompt)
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

    static Func<double, double> readFunctie(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            try
            {
                return Functie0.Parse(Console.ReadLine());
            }
            catch (FormatException ex)
            {
                Console.WriteLine($"Functie Invalida!: {ex.Message}");
            }
        }
    }

    static double fibonacci(Func<double, double> F, double a, double b, double epsilon)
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

    static string findFolder_Grafice([CallerFilePath] string pathProgram = "")
    {
        return Path.Combine(Path.GetDirectoryName(pathProgram)!, "Grafice");
    }

    static void Main()
    {
        Console.WriteLine("0) Introduceti o functie");
        Console.WriteLine("1) e^x - sin(2x), pe [-1, 1]");
        Console.WriteLine("2) e^(-x/9) * sin(x), pe [-3, 1]");
        double optiune = readOption("Optiunea: ");


        Func<double, double> F;
        double a, b;

        if (optiune == 0)
        {
            F = readFunctie("f(x) = ");
            a = readOption("a = ");
            b = readOption("b = ");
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

        double eps = readOption("eps = ");
        if (a >= b || eps <= 0)
        {
            Console.WriteLine("Trebuie a < b si eps > 0.");
            return;
        }

        double xMin = fibonacci(F, a, b, eps);
        Console.WriteLine($"x minim = {xMin:F5}");
        Console.WriteLine($"f minim = {F(xMin):F5}");

        string graficFolder = findFolder_Grafice();
        Directory.CreateDirectory(graficFolder);
        string graficName = $"grafic_{DateTime.Now:yyyyMMdd_HHmmss}.png";
        Grafic.Save(F, a, b, xMin, System.IO.Path.Combine(graficFolder, graficName));

    }

}