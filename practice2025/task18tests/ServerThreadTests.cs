using System;
using System.Threading;
using System.Windows.Input;
using task18;
using Xunit;
using ICommand = task18.ICommand;

namespace task18tests
{
    public class LongRunningTestCommand : ILongRunningCommand
    {
        private int _executionCount = 0;
        private readonly int _requiredExecutions;
        public ManualResetEvent CompletedEvent { get; } = new ManualResetEvent(false);

        public LongRunningTestCommand(int requiredExecutions)
        {
            _requiredExecutions = requiredExecutions;
        }

        public bool IsCompleted => _executionCount >= _requiredExecutions;

        public void Execute()
        {
            _executionCount++;
            if (IsCompleted)
            {
                CompletedEvent.Set();
            }
        }
    }

    public class SimpleTestCommand : ICommand
    {
        public ManualResetEvent ExecutedEvent { get; } = new ManualResetEvent(false);

        public void Execute()
        {
            ExecutedEvent.Set();
        }
    }

    public class ServerThreadTests
    {
        [Fact]
        public void LongRunningCommand_ShouldBeExecutedMultipleTimes()
        {
            var scheduler = new RoundRobinScheduler();
            var serverThread = new ServerThread(scheduler);
            serverThread.Start();

            var longCmd = new LongRunningTestCommand(3);
            serverThread.Enqueue(longCmd);

            bool isCompleted = longCmd.CompletedEvent.WaitOne(3000);

            serverThread.Enqueue(new HardStopCommand(serverThread));
            Thread.Sleep(200);

            Assert.True(isCompleted, "Длительная команда должна была завершиться");
        }

        [Fact]
        public void RoundRobin_ShouldAlternateBetweenCommands()
        {
            var scheduler = new RoundRobinScheduler();
            var serverThread = new ServerThread(scheduler);
            serverThread.Start();

            var cmd1 = new LongRunningTestCommand(2);
            var cmd2 = new LongRunningTestCommand(2);

            serverThread.Enqueue(cmd1);
            serverThread.Enqueue(cmd2);

            bool cmd1Completed = cmd1.CompletedEvent.WaitOne(3000);
            bool cmd2Completed = cmd2.CompletedEvent.WaitOne(3000);

            serverThread.Enqueue(new HardStopCommand(serverThread));
            Thread.Sleep(200);

            Assert.True(cmd1Completed, "Первая команда должна была завершиться");
            Assert.True(cmd2Completed, "Вторая команда должна была завершиться");
        }

        [Fact]
        public void Scheduler_ShouldNotBlockQueue()
        {
            var scheduler = new RoundRobinScheduler();
            var serverThread = new ServerThread(scheduler);
            serverThread.Start();

            var longCmd = new LongRunningTestCommand(5);
            var simpleCmd = new SimpleTestCommand();

            serverThread.Enqueue(longCmd);
            serverThread.Enqueue(simpleCmd);

            bool simpleExecuted = simpleCmd.ExecutedEvent.WaitOne(3000);

            serverThread.Enqueue(new HardStopCommand(serverThread));
            Thread.Sleep(200);

            Assert.True(simpleExecuted, "Простая команда должна выполниться, пока длительная ещё работает");
        }

        [Fact]
        public void HardStop_ShouldStopImmediately()
        {
            var scheduler = new RoundRobinScheduler();
            var serverThread = new ServerThread(scheduler);
            serverThread.Start();

            var cmd1 = new SimpleTestCommand();
            var cmd2 = new SimpleTestCommand();

            serverThread.Enqueue(cmd1);
            serverThread.Enqueue(new HardStopCommand(serverThread));
            serverThread.Enqueue(cmd2);

            bool isCmd1Executed = cmd1.ExecutedEvent.WaitOne(2000);
            Thread.Sleep(200);

            Assert.True(isCmd1Executed);
            Assert.False(cmd2.ExecutedEvent.WaitOne(0));
        }

        [Fact]
        public void SoftStop_ShouldProcessAllCommands()
        {
            var scheduler = new RoundRobinScheduler();
            var serverThread = new ServerThread(scheduler);
            serverThread.Start();

            var cmd1 = new SimpleTestCommand();
            var cmd2 = new SimpleTestCommand();

            serverThread.Enqueue(cmd1);
            serverThread.Enqueue(new SoftStopCommand(serverThread));
            serverThread.Enqueue(cmd2);

            bool isCmd2Executed = cmd2.ExecutedEvent.WaitOne(2000);
            Thread.Sleep(200);

            Assert.True(isCmd2Executed);
        }
    }
}