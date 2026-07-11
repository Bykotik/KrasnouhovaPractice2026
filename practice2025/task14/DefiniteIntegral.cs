using System;
using System.Threading;
using System.Threading.Tasks;

namespace task14
{
    public class DefiniteIntegral
    {
        private static readonly object _lock = new object();

        public static double Solve(double a, double b, Func<double, double> function, double step, int threadsNumber)
        {
            if (function == null)
                throw new ArgumentNullException(nameof(function));
            if (threadsNumber <= 0)
                throw new ArgumentException("Количество потоков должно быть положительным", nameof(threadsNumber));
            if (step <= 0)
                throw new ArgumentException("Шаг должен быть положительным", nameof(step));

            double totalResult = 0.0;
            var barrier = new Barrier(threadsNumber + 1);
            double totalLength = b - a;
            double partLength = totalLength / threadsNumber;

            Thread[] threads = new Thread[threadsNumber];

            for (int i = 0; i < threadsNumber; i++)
            {
                double partA = a + i * partLength;
                double partB = a + (i + 1) * partLength;

                threads[i] = new Thread(() =>
                {
                    double localResult = CalculateTrapezoidal(partA, partB, function, step);

                    lock (_lock)
                    {
                        totalResult += localResult;
                    }

                    barrier.SignalAndWait();
                });

                threads[i].Start();
            }

            barrier.SignalAndWait();

            return totalResult;
        }

        private static double CalculateTrapezoidal(double from, double to, Func<double, double> function, double step)
        {
            double result = 0.0;
            double x = from;

            while (x + step < to)
            {
                result += function(x + step);
                x += step;
            }

            result = (function(from) / 2.0 + result + function(to) / 2.0) * step;

            return result;
        }
    }
}