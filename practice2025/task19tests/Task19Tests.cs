using System;
using System.Threading;
using Xunit;
using task19;

namespace task19tests
{
    public class Task19Tests
    {
        [Fact]
        public void FiveCommands_ThreeExecutionsEach_RoundRobin()
        {
            var scheduler = new RoundRobinScheduler();
            var serverThread = new ServerThread(scheduler);
            serverThread.Start();

            for (int i = 1; i <= 5; i++)
            {
                var command = new TestCommand(i);
                scheduler.Add(command);
            }

            Thread.Sleep(2000);

            serverThread.Enqueue(new HardStopCommand(serverThread));
            Thread.Sleep(200);

        }

        [Fact]
        public void LongRunningCommand_ShouldExecuteMultipleTimes()
        {
            var scheduler = new RoundRobinScheduler();
            var serverThread = new ServerThread(scheduler);
            serverThread.Start();

            var command = new TestCommand(1);
            scheduler.Add(command);

            Thread.Sleep(1000);

            serverThread.Enqueue(new HardStopCommand(serverThread));
            Thread.Sleep(200);

            Assert.True(command.IsCompleted);
        }

        [Fact]
        public void HardStop_ShouldInterruptBeforeCompletion()
        {
            var scheduler = new RoundRobinScheduler();
            var serverThread = new ServerThread(scheduler);
            serverThread.Start();

            var slowCommand = new SlowTestCommand(10); 
            scheduler.Add(slowCommand);

            Thread.Sleep(500);

            serverThread.Enqueue(new HardStopCommand(serverThread));
            Thread.Sleep(200);

            Assert.False(slowCommand.IsCompleted);
        }

        [Fact]
        public void Scheduler_ShouldAlternateBetweenCommands()
        {
            var scheduler = new RoundRobinScheduler();

            var cmd1 = new TestCommand(1);
            var cmd2 = new TestCommand(2);
            var cmd3 = new TestCommand(3);

            scheduler.Add(cmd1);
            scheduler.Add(cmd2);
            scheduler.Add(cmd3);

            var first = scheduler.Select();
            var second = scheduler.Select();
            var third = scheduler.Select();
            var fourth = scheduler.Select(); 

            Assert.Equal(cmd1, first);
            Assert.Equal(cmd2, second);
            Assert.Equal(cmd3, third);
            Assert.Equal(cmd1, fourth); 
        }
    }

    public class SlowTestCommand : ILongRunningCommand
    {
        private readonly int _requiredExecutions;
        private int _counter = 0;

        public SlowTestCommand(int requiredExecutions)
        {
            _requiredExecutions = requiredExecutions;
        }

        public bool IsCompleted => _counter >= _requiredExecutions;

        public void Execute()
        {
            _counter++;
            Console.WriteLine($"SlowCommand גûחמג {_counter}");
            Thread.Sleep(100);
        }
    }
}