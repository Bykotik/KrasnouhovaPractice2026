using System;
using System.Collections.Generic;
using System.Threading;

namespace task19
{
    public class ServerThread
    {
        private readonly Queue<ICommand> _queue = new Queue<ICommand>();
        private readonly object _queueLock = new object();
        private readonly IScheduler _scheduler;
        private readonly IExceptionHandler _exceptionHandler;

        private Thread _thread;
        private bool _isRunning;
        private bool _softStopRequested;

        public Thread WorkerThread => _thread;

        public ServerThread(IScheduler scheduler, IExceptionHandler exceptionHandler = null)
        {
            _scheduler = scheduler ?? throw new ArgumentNullException(nameof(scheduler));
            _exceptionHandler = exceptionHandler ?? new DefaultExceptionHandler();
        }

        public void Start()
        {
            lock (_queueLock)
            {
                if (_thread != null)
                    throw new InvalidOperationException("Поток уже запущен.");

                _isRunning = true;
                _softStopRequested = false;
                _thread = new Thread(WorkerLoop)
                {
                    IsBackground = true,
                    Name = "ServerWorkerThread"
                };
                _thread.Start();
            }
        }

        public void Enqueue(ICommand command)
        {
            if (command == null) throw new ArgumentNullException(nameof(command));

            lock (_queueLock)
            {
                if (!_isRunning)
                    throw new InvalidOperationException("Поток не запущен или уже остановлен.");

                _queue.Enqueue(command);
                Monitor.Pulse(_queueLock);
            }
        }

        internal void StopImmediately()
        {
            lock (_queueLock)
            {
                _isRunning = false;
                _queue.Clear();
                Monitor.Pulse(_queueLock);
            }
        }

        internal void StopGracefully()
        {
            lock (_queueLock)
            {
                _softStopRequested = true;
                Monitor.Pulse(_queueLock);
            }
        }

        private void WorkerLoop()
        {
            while (true)
            {
                ICommand command = null;

                if (_scheduler.HasCommand())
                {
                    command = _scheduler.Select();
                }

                if (command == null)
                {
                    lock (_queueLock)
                    {
                        while (_queue.Count == 0 && _isRunning && !_softStopRequested)
                        {
                            Monitor.Wait(_queueLock, 100);

                            if (_scheduler.HasCommand())
                            {
                                command = _scheduler.Select();
                                break;
                            }
                        }

                        if (command == null)
                        {
                            if (!_isRunning) break;
                            if (_softStopRequested && _queue.Count == 0 && !_scheduler.HasCommand()) break;

                            if (_queue.Count > 0)
                            {
                                command = _queue.Dequeue();
                            }
                        }
                    }
                }

                if (command != null)
                {
                    try
                    {
                        bool isLongRunning = command is ILongRunningCommand;

                        command.Execute();

                        if (isLongRunning && command is ILongRunningCommand longRunning)
                        {
                            if (!longRunning.IsCompleted)
                            {
                                _scheduler.Add(command);
                            }
                            else
                            {
                                if (_scheduler is RoundRobinScheduler rrs)
                                {
                                    rrs.Remove(longRunning);
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        _exceptionHandler.Handle(ex, command);

                        if (command is ILongRunningCommand longRunning && !longRunning.IsCompleted)
                        {
                            _scheduler.Add(command);
                        }
                    }
                }
            }
        }
    }
}