using Common.Primitives.Log;
using Common.UserInterface.Log;
using System;
using System.ComponentModel;
using System.Threading;
using System.Threading.Tasks;

namespace Common.UserInterface.Async
{
    // Source: https://docs.microsoft.com/en-us/archive/msdn-magazine/2014/march/async-programming-patterns-for-asynchronous-mvvm-applications-data-binding
    [Obsolete]
    public sealed class NotifyTaskCompletion : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        private Task internalTask;
        private readonly ILogger logger;

        public NotifyTaskCompletion(Task task, ILogger logger)
        {
            internalTask = task;
            this.logger = logger;
        }

        public NotifyTaskCompletion(Task task, PropertyChangedEventHandler propertyChanged, ILogger logger)
            : this(task, logger)
        {
            PropertyChanged += propertyChanged;
        }

        public bool IsCompleted => internalTask.IsCompleted;

        public bool IsSuccessfullyCompleted => internalTask.Status == TaskStatus.RanToCompletion;

        public bool IsFaulted => internalTask.IsFaulted;

        public AggregateException? Exception => internalTask.Exception;

        public Exception? InnerException => Exception?.InnerException;

        public string? ErrorMessage => InnerException?.Message;

        // Enable properties when needed
        // public TResult Result => IsSuccessfullyCompleted ? internalTask.Result : default;

        // public TaskStatus Status => internalTask.Status;

        // public bool IsNotCompleted => !internalTask.IsCompleted;

        // public bool IsCanceled => internalTask.IsCanceled;

        public async Task RunAsync(CancellationToken cancellationToken)
        {
            if (!internalTask.IsCompleted)
            {
                try
                {
                    await internalTask;
                }
                catch (Exception ex)
                {
                    await logger.LogErrorAsync($"Something went wrong while executing {nameof(NotifyTaskCompletion)}", ex, cancellationToken);
                }
            }

            await NotifyChange(internalTask, cancellationToken);
        }

        private async Task NotifyChange(Task task, CancellationToken cancellationToken)
        {
            await logger.LogDebugAsync($"{nameof(NotifyTaskCompletion)} finished.", cancellationToken);
            var propertyChanged = PropertyChanged;

            propertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(IsCompleted)));
            // propertyChanged.Invoke(this, new PropertyChangedEventArgs(nameof(Status)));
            // propertyChanged.Invoke(this, new PropertyChangedEventArgs(nameof(IsNotCompleted)));

            if (task.IsCanceled)
            {
                // propertyChanged.Invoke(this, new PropertyChangedEventArgs(nameof(IsCanceled)));
            }
            else if (task.IsFaulted)
            {
                propertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(IsFaulted)));
                propertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Exception)));
                propertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(InnerException)));
                propertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(ErrorMessage)));
            }
            else
            {
                propertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(IsSuccessfullyCompleted)));
                // propertyChanged.Invoke(this, new PropertyChangedEventArgs(nameof(Result)));
            }
        }
    }
}
