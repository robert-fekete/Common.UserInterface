using Common.UserInterface.Log;
using System;
using System.ComponentModel;
using System.Threading.Tasks;

namespace Common.UserInterface.Async
{
    public class BlockingOperationViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        public BlockingOperationViewModel(Logger logger)
        {
            LoadingMessage = "Loading...";
            Logger = logger;
        }

        public NotifyTaskCompletion? Operation { get; private set; }
        public string LoadingMessage { get; private set; }
        public Logger Logger { get; }

        public async Task StartOperationAsync(Task operation, string loadingMessage)
        {
            if (Operation != null && !Operation.IsCompleted)
            {
                throw new InvalidOperationException("An operation is already running.");
            }

            LoadingMessage = loadingMessage;
            Operation = new NotifyTaskCompletion(operation, Logger);

            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(LoadingMessage)));
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Operation)));

            await Operation.RunAsync();
        }
    }
}
