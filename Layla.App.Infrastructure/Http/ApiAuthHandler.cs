using System.Net.Http.Headers;
namespace Layla.App.Infrastructure.Http
{
    public class ApiAuthHandler(IApiAuthTokenProvider tokenProvider) : DelegatingHandler
    {
        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct)
        {
            var token = await tokenProvider.GetTokenAsync(ct).ConfigureAwait(false);

            if (!string.IsNullOrWhiteSpace(token))
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

            return await base.SendAsync(request, ct).ConfigureAwait(false);
        }
    }
}
