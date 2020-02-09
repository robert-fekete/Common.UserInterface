using System;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Input;
using Common.UserInterface.Utils;

namespace Common.UserInterface.Log
{
    public class Logger : ILogger
    {
        private const string LINE_TEMPLATE = "{0:MM/dd/yy HH:mm:ss}    [{1, -7}]    {2}";

        private string filePath;

        public Logger(string filePath)
        {
            this.filePath = filePath;
            OpenLogCommand = new CustomCommand(OpenLog, null);
        }

        public ObservableCollection<string> LogMessages { get; } = new ObservableCollection<string>();
        public ICommand OpenLogCommand { get; }

        async Task ILogger.LogDebugAsync(string message, CancellationToken cancellationToken)
        {
            await LogMessageAsync(message, LogLevel.Debug, cancellationToken);
        }

        async Task ILogger.LogDebugAsync(string message, Exception ex, CancellationToken cancellationToken)
        {
            await LogExceptionAsync(message, ex, LogLevel.Debug, cancellationToken);
        }

        async Task ILogger.LogInfoAsync(string message, CancellationToken cancellationToken)
        {
            await LogMessageAsync(message, LogLevel.Info, cancellationToken);
        }

        async Task ILogger.LogInfoAsync(string message, Exception ex, CancellationToken cancellationToken)
        {
            await LogExceptionAsync(message, ex, LogLevel.Info, cancellationToken);
        }

        async Task ILogger.LogWarningAsync(string message, CancellationToken cancellationToken)
        {
            await LogMessageAsync(message, LogLevel.Warning, cancellationToken);
        }

        async Task ILogger.LogWarningAsync(string message, Exception ex, CancellationToken cancellationToken)
        {
            await LogExceptionAsync(message, ex, LogLevel.Warning, cancellationToken);
        }

        async Task ILogger.LogErrorAsync(string message, CancellationToken cancellationToken)
        {
            await LogMessageAsync(message, LogLevel.Error, cancellationToken);
        }

        async Task ILogger.LogErrorAsync(string message, Exception ex, CancellationToken cancellationToken)
        {
            await LogExceptionAsync(message, ex, LogLevel.Error, cancellationToken);
        }

        private async Task LogMessageAsync(string message, LogLevel logLevel, CancellationToken cancellationToken = default(CancellationToken))
        {
            var timeStamp = DateTime.Now;
            await LogLineAsync(message, logLevel, timeStamp, cancellationToken);
        }

        private async Task LogExceptionAsync(string message, Exception ex, LogLevel logLevel, CancellationToken cancellationToken = default(CancellationToken))
        {
            var timeStamp = DateTime.Now;
            await LogLineAsync(message, logLevel, timeStamp, cancellationToken);
            await LogLineAsync(ex.Message, logLevel, timeStamp, cancellationToken);
            if (ex.StackTrace != null)
            {
                await LogLineAsync(ex.StackTrace, logLevel, timeStamp, cancellationToken);
            }
        }

        private async Task LogLineAsync(string message, LogLevel logLevel, DateTime timeStamp, CancellationToken cancellationToken = default(CancellationToken))
        {
            var line = string.Format(LINE_TEMPLATE, timeStamp, logLevel, message);

            LogMessages.Add(line);
            await File.AppendAllLinesAsync(filePath, new[] { line }, cancellationToken);
        }

        private Task OpenLog(object arg)
        {
            Process.Start("notepad.exe", filePath);

            return Task.CompletedTask;
        }

        private enum LogLevel
        {
            Debug,
            Info,
            Warning,
            Error
        }
    }
}
