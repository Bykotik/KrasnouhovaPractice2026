using System;
using System.Collections.Generic;

namespace task19
{
    public class RoundRobinScheduler : IScheduler
    {
        private readonly List<ICommand> _commands = new List<ICommand>();
        private readonly object _lock = new object();
        private int _currentIndex = 0;

        public bool HasCommand()
        {
            lock (_lock)
            {
                return _commands.Count > 0;
            }
        }

        public ICommand Select()
        {
            lock (_lock)
            {
                if (_commands.Count == 0)
                    return null;

                var command = _commands[_currentIndex];
                _currentIndex = (_currentIndex + 1) % _commands.Count;

                return command;
            }
        }

        public void Add(ICommand cmd)
        {
            if (cmd == null) throw new ArgumentNullException(nameof(cmd));

            lock (_lock)
            {
                _commands.Add(cmd);
            }
        }

        public void Remove(ICommand cmd)
        {
            if (cmd == null) throw new ArgumentNullException(nameof(cmd));

            lock (_lock)
            {
                _commands.Remove(cmd);

                if (_currentIndex >= _commands.Count && _commands.Count > 0)
                {
                    _currentIndex = 0;
                }
            }
        }
    }
}