using System;
using System.Threading;

namespace task18
{
    public class HardStopCommand : ICommand
    {
        private readonly ServerThread _targetThread;

        public HardStopCommand(ServerThread targetThread)
        {
            _targetThread = targetThread ?? throw new ArgumentNullException(nameof(targetThread));
        }

        public void Execute()
        {
            if (Thread.CurrentThread != _targetThread.WorkerThread)
            {
                throw new InvalidOperationException("HardStopCommand может быть выполнена только целевым потоком.");
            }

            _targetThread.StopImmediately();
        }
    }

    public class SoftStopCommand : ICommand
    {
        private readonly ServerThread _targetThread;

        public SoftStopCommand(ServerThread targetThread)
        {
            _targetThread = targetThread ?? throw new ArgumentNullException(nameof(targetThread));
        }

        public void Execute()
        {
            if (Thread.CurrentThread != _targetThread.WorkerThread)
            {
                throw new InvalidOperationException("SoftStopCommand может быть выполнена только целевым потоком.");
            }

            _targetThread.StopGracefully();
        }
    }
}