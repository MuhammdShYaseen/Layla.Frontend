using Microsoft.Extensions.Logging;
using System.Diagnostics;

namespace Layla.App.Infrastructure.Logging
{
    public sealed class LoggingHandler(ILogger<LoggingHandler> logger) : DelegatingHandler
    {
        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct)
        {
            var id = Guid.NewGuid().ToString("N")[..8];
            var sw = Stopwatch.StartNew();

            logger.LogInformation("[{Id}] → {Method} {Url}",
                id, request.Method, request.RequestUri);

            try
            {
                var response = await base.SendAsync(request, ct).ConfigureAwait(false);
                sw.Stop();

                logger.Log(
                    response.IsSuccessStatusCode ? LogLevel.Information : LogLevel.Warning,
                    "[{Id}] ← {Status} ({Elapsed}ms)",
                    id, (int)response.StatusCode, sw.ElapsedMilliseconds);

                return response;
            }
            catch (Exception ex)
            {
                sw.Stop();
                logger.LogError(ex, "[{Id}] ✗ Failed ({Elapsed}ms)", id, sw.ElapsedMilliseconds);
                throw;
            }
        }
    }
}
