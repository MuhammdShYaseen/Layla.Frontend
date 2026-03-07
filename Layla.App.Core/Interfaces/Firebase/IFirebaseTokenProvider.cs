

namespace Layla.App.Core.Interfaces.Firebase
{
    public interface IFirebaseTokenProvider
    {
        Task<string?> GetTokenAsync(CancellationToken ct);

        Task<string?> RefreshTokenAsync(CancellationToken ct);
    }
}
