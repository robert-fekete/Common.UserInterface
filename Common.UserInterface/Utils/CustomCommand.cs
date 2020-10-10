using System;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Input;
using Common.Primitives.Log;
using Common.UserInterface.Log;

namespace Common.UserInterface.Utils
{
    public class CustomCommand : ICommand
    {
        private EventHandler? canExecuteChanged;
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
            add
            {
                canExecuteChanged += value;
                CommandManager.RequerySuggested += value;
            }
            remove
            {
                canExecuteChanged -= value;
                CommandManager.RequerySuggested -= value;
            }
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
                logger?.LogErrorAsync("Async execution of the command failed.", ex, CancellationToken.None);
            }
        }

        public void TriggerCanExecuteChanged()
        {
            canExecuteChanged?.Invoke(this, EventArgs.Empty);
        }
    }
}
