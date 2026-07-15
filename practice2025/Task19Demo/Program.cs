using System;
using System.Threading;

namespace task19
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Демонстрация длительных операций \n");

            var scheduler = new RoundRobinScheduler();
            var serverThread = new ServerThread(scheduler);
            serverThread.Start();

            for (int i = 1; i <= 5; i++)
            {
                var command = new TestCommand(i);
                scheduler.Add(command); 
            }

            Thread.Sleep(3000);

            Console.WriteLine("\n--- Остановка потока (HardStop) ---");
            serverThread.Enqueue(new HardStopCommand(serverThread));

            Thread.Sleep(500);
            Console.WriteLine("\n Завершено ");
        }
    }
}