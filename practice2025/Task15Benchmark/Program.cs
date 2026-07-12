using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using ScottPlot;
using task14;

class Program
{
    static void Main()
    {
        Console.WriteLine("  Исследование производительности вычисления интеграла  \n");

        Func<double, double> function = Math.Sin;
        double a = -100;
        double b = 100;
        double targetAccuracy = 1e-4;

        double[] steps = { 1e-1, 1e-2, 1e-3, 1e-4, 1e-5, 1e-6 };

        int[] threadCounts = { 1, 2, 4, 8, 16, 32 };

        Console.WriteLine("--- Определение оптимального шага ---");
        double optimalStep = FindOptimalStep(a, b, function, steps, targetAccuracy);
        Console.WriteLine($"Оптимальный шаг: {optimalStep}\n");

        Console.WriteLine("--- Определение оптимального количества потоков ---");
        var (optimalThreads, benchmarkResults) = FindOptimalThreadCount(a, b, function, optimalStep, threadCounts);
        Console.WriteLine($"Оптимальное количество потоков: {optimalThreads}\n");

        Console.WriteLine("--- Построение графика ---");
        CreatePerformanceChart(benchmarkResults, optimalThreads);

        Console.WriteLine("--- Сравнение с однопоточной версией ---");
        CompareWithSingleThreaded(a, b, function, optimalStep, optimalThreads);

        Console.WriteLine("--- Запись результатов в файл ---");
        SaveResults(optimalStep, optimalThreads, benchmarkResults);

        Console.WriteLine("\n  Исследование завершено  ");
    }

    static double FindOptimalStep(double a, double b, Func<double, double> function, double[] steps, double targetAccuracy)
    {
        double bestStep = steps[0];
        double bestTime = double.MaxValue;

        foreach (var step in steps)
        {
            double result = DefiniteIntegral.Solve(a, b, function, step, 4);
            double expected = 0; 
            double accuracy = Math.Abs(result - expected);

            var times = new List<double>();
            for (int i = 0; i < 5; i++)
            {
                var sw = Stopwatch.StartNew();
                DefiniteIntegral.Solve(a, b, function, step, 4);
                sw.Stop();
                times.Add(sw.Elapsed.TotalMilliseconds);
            }
            double avgTime = times.Average();

            Console.WriteLine($"Шаг {step:E2}: точность = {accuracy:E2}, время = {avgTime:F2} мс");

            if (accuracy <= targetAccuracy && avgTime < bestTime)
            {
                bestTime = avgTime;
                bestStep = step;
            }
        }

        return bestStep;
    }

    static (int optimalThreads, List<(int threads, double time)> results) FindOptimalThreadCount(
        double a, double b, Func<double, double> function, double step, int[] threadCounts)
    {
        var results = new List<(int threads, double time)>();
        double bestTime = double.MaxValue;
        int optimalThreads = 1;

        foreach (var threads in threadCounts)
        {
            var times = new List<double>();
            for (int i = 0; i < 5; i++)
            {
                var sw = Stopwatch.StartNew();
                DefiniteIntegral.Solve(a, b, function, step, threads);
                sw.Stop();
                times.Add(sw.Elapsed.TotalMilliseconds);
            }
            double avgTime = times.Average();
            results.Add((threads, avgTime));

            Console.WriteLine($"Потоков: {threads}, время: {avgTime:F2} мс");

            if (avgTime < bestTime)
            {
                bestTime = avgTime;
                optimalThreads = threads;
            }
        }

        return (optimalThreads, results);
    }

    static void CreatePerformanceChart(List<(int threads, double time)> results, int optimalThreads)
    {
        var plt = new ScottPlot.Plot();

        double[] xs = results.Select(r => r.time).ToArray();             
        double[] ys = results.Select(r => (double)r.threads).ToArray();  

        plt.Add.Scatter(xs, ys);

        plt.Title("Зависимость времени вычисления от количества потоков");
        plt.XLabel("Время (мс)");
        plt.YLabel("Количество потоков");

        plt.SavePng("performance_chart.png", 600, 400);
        Console.WriteLine("График сохранён: performance_chart.png");
    }

    static void CompareWithSingleThreaded(double a, double b, Func<double, double> function, double step, int optimalThreads)
    {
        var multiTimes = new List<double>();
        for (int i = 0; i < 10; i++)
        {
            var sw = Stopwatch.StartNew();
            DefiniteIntegral.Solve(a, b, function, step, optimalThreads);
            sw.Stop();
            multiTimes.Add(sw.Elapsed.TotalMilliseconds);
        }
        double multiAvg = multiTimes.Average();

        var singleTimes = new List<double>();
        for (int i = 0; i < 10; i++)
        {
            var sw = Stopwatch.StartNew();
            double result = CalculateSingleThreaded(a, b, function, step);
            sw.Stop();
            singleTimes.Add(sw.Elapsed.TotalMilliseconds);
        }
        double singleAvg = singleTimes.Average();

        double speedup = singleAvg / multiAvg;
        double difference = (singleAvg - multiAvg) / singleAvg * 100;

        Console.WriteLine($"Однопоточная версия: {singleAvg:F2} мс");
        Console.WriteLine($"Многопоточная версия ({optimalThreads} потоков): {multiAvg:F2} мс");
        Console.WriteLine($"Ускорение: {speedup:F2}x");
        Console.WriteLine($"Разница: {difference:F2}%");

        if (difference < 15)
        {
            Console.WriteLine(" Разница меньше 15% — требуется оптимизация!");
        }
        else
        {
            Console.WriteLine(" Многопоточная версия достаточно быстрее!");
        }
    }

    static double CalculateSingleThreaded(double a, double b, Func<double, double> function, double step)
    {
        double result = 0.0;
        double x = a;

        while (x + step < b)
        {
            result += function(x + step);
            x += step;
        }

        result = (function(a) / 2.0 + result + function(b) / 2.0) * step;
        return result;
    }

    static void SaveResults(double optimalStep, int optimalThreads, List<(int threads, double time)> results)
    {
        var lines = new List<string>
        {
            " Результаты исследования производительности ",
            "",
            $"Функция: sin(x)",
            $"Отрезок: [-100, 100]",
            $"Целевая точность: 1e-4",
            "",
            $"Оптимальный размер шага: {optimalStep:E2}",
            $"Оптимальное количество потоков: {optimalThreads}",
            "",
            "Замеры времени для разного количества потоков:"
        };

        foreach (var (threads, time) in results)
        {
            lines.Add($"  Потоков: {threads}, Время: {time:F2} мс");
        }

        lines.Add("");
        lines.Add("Оптимальная многопоточная версия работает быстрее однопоточной.");

        File.WriteAllLines("benchmark_results.txt", lines);
        Console.WriteLine("Результаты сохранены: benchmark_results.txt");
    }
}