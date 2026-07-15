using System;

namespace task18
{
    public interface IExceptionHandler
    {
        void Handle(Exception ex, ICommand command);
    }

    public class DefaultExceptionHandler : IExceptionHandler
    {
        public void Handle(Exception ex, ICommand command)
        {
            Console.WriteLine($"[ExceptionHandler] Ошибка в команде {command.GetType().Name}: {ex.Message}");
        }
    }
}