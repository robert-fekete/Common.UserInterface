using Common.Primitives.Log;
using System;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Input;

namespace Common.UserInterface.Utils
{
    public class CustomCommand : ICommand
    {
        private EventHandler? canExecuteChanged;
        private readonly Func<object, Task>? asyncAction;
        private readonly Action<object>? action;
        private readonly ILogger? logger;
        private readonly Predicate<object>? canExecute;

        public CustomCommand(Func<object, Task> action, ILogger logger)
            : this(action, null, logger)
        { }

        public CustomCommand(Func<object, Task> action, Predicate<object>? canExecute, ILogger logger)
        {
            asyncAction = action;
            this.canExecute = canExecute;
            this.logger = logger;
        }

        public CustomCommand(Action<object> action, ILogger logger)
            : this(action, null, logger)
        { }

        public CustomCommand(Action<object> action, Predicate<object>? canExecute, ILogger logger)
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
                // Only one of these is not null
                action?.Invoke(parameter);
                await (asyncAction?.Invoke(parameter) ?? Task.CompletedTask);
            }
            catch (Exception ex)
            {
                await (logger?.LogErrorAsync("Async execution of the command failed.", ex, CancellationToken.None) ?? Task.CompletedTask);
            }
        }

        public void TriggerCanExecuteChanged()
        {
            canExecuteChanged?.Invoke(this, EventArgs.Empty);
        }
    }
}
