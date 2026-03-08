
namespace Layla.App.Infrastructure.Http
{
    public interface IApiAuthTokenProvider
    {
        Task<string?> GetTokenAsync(CancellationToken ct = default);
    }
}
