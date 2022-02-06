using Common.Primitives.Log;
using Common.UserInterface.Log;
using System;
using System.ComponentModel;
using System.Threading;
using System.Threading.Tasks;

namespace Common.UserInterface.Async
{
    [Obsolete]
    public class BlockingOperationViewModel : INotifyPropertyChanged
    {
        private readonly ILogger logger;

        public event PropertyChangedEventHandler? PropertyChanged;

        public BlockingOperationViewModel(LoggerViewModel loggerViewModel, ILogger logger)
        {
            LoadingMessage = "Loading...";
            LoggerViewModel = loggerViewModel;
            this.logger = logger;
        }

        public NotifyTaskCompletion? Operation { get; private set; }
        public string LoadingMessage { get; private set; }
        public LoggerViewModel LoggerViewModel { get; }

        public async Task StartOperationAsync(Task operation, string loadingMessage, CancellationToken cancellationToken)
        {
            if (Operation != null && !Operation.IsCompleted)
            {
                throw new InvalidOperationException("An operation is already running.");
            }

            LoadingMessage = loadingMessage;
            Operation = new NotifyTaskCompletion(operation, logger);

            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(LoadingMessage)));
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Operation)));

            await Operation.RunAsync(cancellationToken);
        }
    }
}
