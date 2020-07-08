using System.Threading;
using System.Threading.Tasks;

namespace Common.UserInterface.SplashScreen
{
    public interface IInitializable
    {
        Task InitAsync(CancellationToken cancellationToken);
    }
}
