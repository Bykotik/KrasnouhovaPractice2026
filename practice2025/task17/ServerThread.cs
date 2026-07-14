using System;
using System.Collections.Generic;
using System.Threading;

namespace task17
{
    public class ServerThread
    {
        private readonly Queue<ICommand> _queue = new Queue<ICommand>();
        private readonly object _lock = new object();
        private readonly IExceptionHandler _exceptionHandler;

        private Thread _thread;
        private bool _isRunning;
        private bool _softStopRequested;

        public Thread WorkerThread => _thread;

        public ServerThread(IExceptionHandler exceptionHandler = null)
        {
            _exceptionHandler = exceptionHandler ?? new DefaultExceptionHandler();
        }

        public void Start()
        {
            lock (_lock)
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

            lock (_lock)
            {
                if (!_isRunning)
                    throw new InvalidOperationException("Поток не запущен или уже остановлен.");

                _queue.Enqueue(command);
                Monitor.Pulse(_lock); 
            }
        }
        internal void StopImmediately()
        {
            lock (_lock)
            {
                _isRunning = false;
                _queue.Clear(); 
                Monitor.Pulse(_lock); 
            }
        }

       
        internal void StopGracefully()
        {
            lock (_lock)
            {
                _softStopRequested = true;
                
                Monitor.Pulse(_lock);
            }
        }

        private void WorkerLoop()
        {
            while (true)
            {
                ICommand command = null;

                lock (_lock)
                {
                   
                    while (_queue.Count == 0 && _isRunning && !_softStopRequested)
                    {
                        Monitor.Wait(_lock);
                    }

                    
                    if (!_isRunning) break; 
                    if (_softStopRequested && _queue.Count == 0) break; 

                    command = _queue.Dequeue();
                }

                
                if (command != null)
                {
                    try
                    {
                        command.Execute();
                    }
                    catch (Exception ex)
                    {
                        
                        _exceptionHandler.Handle(ex, command);
                    }
                }
            }
        }
    }
}