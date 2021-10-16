using Common.Primitives.Log;
using Common.UserInterface.Utils;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading.Tasks;
using System.Windows.Input;

namespace Common.UserInterface.Log
{
    public class LoggerViewModel
    {
        private readonly ILoggerModel uiLogProvider;

        public LoggerViewModel(ILoggerModel uiLogProvider, ILogger logger)
        {
            OpenLogCommand = new CustomCommand(OpenLog, _ => IsPathProvided, logger);
            this.uiLogProvider = uiLogProvider;
        }

        public List<string> LogMessages => uiLogProvider.LogMessages;
        public ICommand OpenLogCommand { get; }
        private bool IsPathProvided => !string.IsNullOrEmpty(uiLogProvider.FilePath);

        private Task OpenLog(object arg)
        {
            if (IsPathProvided)
            {
                Process.Start("notepad.exe", uiLogProvider.FilePath);
            }

            return Task.CompletedTask;
        }
    }
}
