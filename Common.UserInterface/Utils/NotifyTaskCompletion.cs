using Common.UserInterface.Log;
using System;
using System.ComponentModel;
using System.Threading.Tasks;

namespace Common.UserInterface.Utils
{
    // Source: https://docs.microsoft.com/en-us/archive/msdn-magazine/2014/march/async-programming-patterns-for-asynchronous-mvvm-applications-data-binding
    public sealed class NotifyTaskCompletion<TResult> : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        private Task<TResult> internalTask;
        private readonly ILogger logger;

        public NotifyTaskCompletion(Task<TResult> task, ILogger logger)
        {
            internalTask = task;
            this.logger = logger;
        }

        public NotifyTaskCompletion(Task<TResult> task, PropertyChangedEventHandler propertyChanged, ILogger logger)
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

        public async Task RunAsync()
        {
            if (!internalTask.IsCompleted)
            {
                try
                {
                    await internalTask;
                }
                catch (Exception ex)
                {
                    await logger.LogErrorAsync($"Something went wrong while executing {nameof(NotifyTaskCompletion<TResult>)}", ex);
                }
            }

            await NotifyChange(internalTask);
        }

        private async Task NotifyChange(Task task)
        {

            await logger.LogDebugAsync($"{nameof(NotifyTaskCompletion<TResult>)} finished.");
            var propertyChanged = PropertyChanged;
            if (propertyChanged is null)
            {
                return;
            }

            propertyChanged.Invoke(this, new PropertyChangedEventArgs(nameof(IsCompleted)));
            // propertyChanged.Invoke(this, new PropertyChangedEventArgs(nameof(Status)));
            // propertyChanged.Invoke(this, new PropertyChangedEventArgs(nameof(IsNotCompleted)));

            if (task.IsCanceled)
            {
                // propertyChanged.Invoke(this, new PropertyChangedEventArgs(nameof(IsCanceled)));
            }
            else if (task.IsFaulted)
            {
                propertyChanged.Invoke(this, new PropertyChangedEventArgs(nameof(IsFaulted)));
                propertyChanged.Invoke(this, new PropertyChangedEventArgs(nameof(Exception)));
                propertyChanged.Invoke(this, new PropertyChangedEventArgs(nameof(InnerException)));
                propertyChanged.Invoke(this, new PropertyChangedEventArgs(nameof(ErrorMessage)));
            }
            else
            {
                propertyChanged.Invoke(this, new PropertyChangedEventArgs(nameof(IsSuccessfullyCompleted)));
                // propertyChanged.Invoke(this, new PropertyChangedEventArgs(nameof(Result)));
            }
        }
    }
}
