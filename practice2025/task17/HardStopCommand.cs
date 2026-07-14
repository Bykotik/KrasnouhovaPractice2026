using System;
using System.Threading;

namespace task17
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
}