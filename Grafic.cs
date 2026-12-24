using System;
using System.IO;

namespace T8
{
    static class Grafic
    {
        public static void Save(Func<double, double> F, double a, double b,
                                    double xMin, string fisier)
        {
            // calcul puncte grafic
            var (xs, ys) = Sample(F, a, b, 1000);

            // creeare grafic gol
            ScottPlot.Plot plot = new();

            // trasare curba
            var curba = plot.Add.Scatter(xs, ys);
            curba.MarkerSize = 0;
            curba.LineWidth = 2;
            curba.LegendText = "f(x)";

            // marcare minim
            double yMin = F(xMin);
            if (double.IsFinite(yMin))
            {
                var punct = plot.Add.Marker(xMin, yMin);
                punct.Size = 12;
                punct.Color = ScottPlot.Colors.Red;
                punct.LegendText = $"minim ({xMin:F5}; {yMin:F5})";
            }

            // titlu, etichete 
            plot.Title($"Graficul functiei pe [{a}, {b}]");
            plot.XLabel("x");
            plot.YLabel("f(x)");
            plot.ShowLegend();

            // salvare imagine
            plot.SavePng(fisier, 900, 600);
            Console.WriteLine($"Grafic salvat in: {Path.GetFullPath(fisier)}");
        }

        // impartirea [a, b] in n-1 intervale egale + calcul f in fiecare punct
        private static (double[] xs, double[] ys) Sample(
            Func<double, double> F, double a, double b, int n)
        {
            double[] xs = new double[n];
            double[] ys = new double[n];
            double pas = (b - a) / (n - 1);

            for (int i = 0; i < n; i++)
            {
                xs[i] = a + i * pas;
                double y = F(xs[i]);

                // nu se pot trasa numere nedefinite
                // NaN va lasa un gol in curba
                ys[i] = double.IsFinite(y) ? y : double.NaN;
            }

            return (xs, ys);
        }
    }
}