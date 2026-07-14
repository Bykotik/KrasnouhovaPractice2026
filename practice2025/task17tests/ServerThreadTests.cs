using System;
using System.Threading;
using Xunit;
using task17;

namespace task17tests
{

    public class TestCommand : ICommand
    {
        public ManualResetEvent ExecutedEvent { get; } = new ManualResetEvent(false);
        public Action OnExecute { get; set; }

        public void Execute()
        {
            OnExecute?.Invoke();
            ExecutedEvent.Set();
        }
    }

    public class ServerThreadTests
    {
        [Fact]
        public void HardStop_ShouldStopImmediatelyAndDiscardRemainingCommands()
        {
            var serverThread = new ServerThread();
            serverThread.Start();

            var cmd1 = new TestCommand();
            var cmd2 = new TestCommand(); 

            serverThread.Enqueue(cmd1);
            serverThread.Enqueue(new HardStopCommand(serverThread));
            serverThread.Enqueue(cmd2);

            bool isCmd1Executed = cmd1.ExecutedEvent.WaitOne(2000);

            Thread.Sleep(200);

            Assert.True(isCmd1Executed, "Первая команда должна была выполниться");
            Assert.False(cmd2.ExecutedEvent.WaitOne(0), "Вторая команда НЕ должна была выполниться из-за HardStop");
        }

        [Fact]
        public void SoftStop_ShouldProcessAllQueuedCommandsBeforeStopping()
        {
            var serverThread = new ServerThread();
            serverThread.Start();

            var cmd1 = new TestCommand();
            var cmd2 = new TestCommand();
            serverThread.Enqueue(cmd1);
            serverThread.Enqueue(new SoftStopCommand(serverThread));
            serverThread.Enqueue(cmd2);

            bool isCmd2Executed = cmd2.ExecutedEvent.WaitOne(2000);

            Thread.Sleep(200);

            Assert.True(isCmd2Executed, "Вторая команда должна была выполниться, так как SoftStop ждет опустошения очереди");
        }

        [Fact]
        public void HardStop_ExecutedFromWrongThread_ShouldThrow()
        {
            var serverThread = new ServerThread();
            serverThread.Start();

            var wrongThreadCommand = new HardStopCommand(serverThread);
            var ex = Assert.Throws<InvalidOperationException>(() => wrongThreadCommand.Execute());
            Assert.Contains("только целевым потоком", ex.Message);
        }

        [Fact]
        public void SoftStop_ExecutedFromWrongThread_ShouldThrow()
        {
            var serverThread = new ServerThread();
            serverThread.Start();

            var wrongThreadCommand = new SoftStopCommand(serverThread);

            var ex = Assert.Throws<InvalidOperationException>(() => wrongThreadCommand.Execute());
            Assert.Contains("только целевым потоком", ex.Message);
        }

        [Fact]
        public void ExceptionInCommand_ShouldBeCaughtAndPassedToHandler()
        {
            Exception caughtEx = null;
            ICommand caughtCmd = null;

            var handler = new MockExceptionHandler((ex, cmd) =>
            {
                caughtEx = ex;
                caughtCmd = cmd;
            });

            var serverThread = new ServerThread(handler);
            serverThread.Start();

            var failingCmd = new TestCommand
            {
                OnExecute = () => throw new ApplicationException("Test Exception")
            };

            serverThread.Enqueue(failingCmd);

            failingCmd.ExecutedEvent.WaitOne(2000);
            Thread.Sleep(200);

            Assert.NotNull(caughtEx);
            Assert.IsType<ApplicationException>(caughtEx);
            Assert.Equal("Test Exception", caughtEx.Message);
            Assert.Same(failingCmd, caughtCmd);
        }
    }
    public class MockExceptionHandler : IExceptionHandler
    {
        private readonly Action<Exception, ICommand> _onHandle;
        public MockExceptionHandler(Action<Exception, ICommand> onHandle) => _onHandle = onHandle;
        public void Handle(Exception ex, ICommand command) => _onHandle(ex, command);
    }
}