using Common.Primitives.Log;
using Common.UserInterface.Utils;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Input;

namespace Common.UserInterface.Log
{
    public class LoggerViewModel : ILogProvider
    {
        private string? filePath;
        public LoggerViewModel()
            : this(null)
        { }

        public LoggerViewModel(string? filePath)
        {
            this.filePath = filePath;
            OpenLogCommand = new CustomCommand(OpenLog, _ => IsPathProvided, null);
        }

        public List<string> LogMessages { get; } = new List<string>();
        public ICommand OpenLogCommand { get; }
        private bool IsPathProvided => !string.IsNullOrEmpty(filePath);

        public Task LogLineAsync(string line, CancellationToken cancellationToken)
        {
            LogMessages.Add(line);
            return Task.CompletedTask;
        }

        private Task OpenLog(object arg)
        {
            if (IsPathProvided)
            {
                Process.Start("notepad.exe", filePath);
            }

            return Task.CompletedTask;
        }
    }
}
