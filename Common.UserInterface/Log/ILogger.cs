using System;
using System.Threading;
using System.Threading.Tasks;

namespace Common.UserInterface.Log
{
    public interface ILogger
    {
        Task LogDebugAsync(string message, CancellationToken cancellationToken = default(CancellationToken));
        Task LogDebugAsync(string message, Exception ex, CancellationToken cancellationToken = default(CancellationToken));
        Task LogInfoAsync(string message, CancellationToken cancellationToken = default(CancellationToken));
        Task LogInfoAsync(string message, Exception ex, CancellationToken cancellationToken = default(CancellationToken));
        Task LogWarningAsync(string message, CancellationToken cancellationToken = default(CancellationToken));
        Task LogWarningAsync(string message, Exception ex, CancellationToken cancellationToken = default(CancellationToken));
        Task LogErrorAsync(string message, CancellationToken cancellationToken = default(CancellationToken));
        Task LogErrorAsync(string message, Exception ex, CancellationToken cancellationToken = default(CancellationToken));
    }
}
