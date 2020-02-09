using System;
using System.Threading.Tasks;
using System.Windows.Input;
using Common.UserInterface.Log;

namespace Common.UserInterface.Utils
{
    public class CustomCommand : ICommand
    {
        private readonly Func<object, Task> action;
        private readonly ILogger? logger;
        private readonly Predicate<object>? canExecute;
        
        public CustomCommand(Func<object, Task> action, ILogger? logger)
            : this(action, null, logger)
        { }

        public CustomCommand(Func<object, Task> action, Predicate<object>? canExecute, ILogger? logger)
        {
            this.action = action;
            this.canExecute = canExecute;
            this.logger = logger;
        }

        public event EventHandler CanExecuteChanged
        {
            add { CommandManager.RequerySuggested += value; }
            remove { CommandManager.RequerySuggested -= value; }
        }

        public bool CanExecute(object parameter)
        {
            return canExecute?.Invoke(parameter) ?? true;
        }

        public async void Execute(object parameter)
        {
            try
            {
                await action(parameter);
            }
            catch (Exception ex)
            {
                logger?.LogErrorAsync("Async execution of the command failed.", ex);
            }
        }
    }
}
