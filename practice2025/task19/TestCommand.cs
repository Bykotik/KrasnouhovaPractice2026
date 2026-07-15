using System;

namespace task19
{
    public class TestCommand : ILongRunningCommand
    {
        private readonly int _id;
        private int _counter = 0;
        private const int MaxExecutions = 3;

        public TestCommand(int id)
        {
            _id = id;
        }

        public bool IsCompleted => _counter >= MaxExecutions;

        public void Execute()
        {
            if (_counter < MaxExecutions)
            {
                _counter++;
                Console.WriteLine($"Поток {_id} вызов {_counter}");
            }
        }
    }
}