

namespace Layla.App.Infrastructure.Http
{
    public interface IApiClient
    {
        Task<T> GetAsync<T>(string url, CancellationToken ct = default);
        Task<T> PostAsync<T>(string url, object body, CancellationToken ct = default);
        Task<T> PutAsync<T>(string url, object body, CancellationToken ct = default);
        Task<T> PatchAsync<T>(string url, object body, CancellationToken ct = default);
        Task DeleteAsync(string url, CancellationToken ct = default);
    }
}
