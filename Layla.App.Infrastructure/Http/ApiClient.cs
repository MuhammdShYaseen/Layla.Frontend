using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Net;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Layla.App.Common.GenericResponseModels;

namespace Layla.App.Infrastructure.Http
{
    public sealed class ApiClient : IApiClient
    {
        private readonly HttpClient _http;

        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            PropertyNameCaseInsensitive = true,
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        };

        public ApiClient(HttpClient http)
        {
            _http = http ?? throw new ArgumentNullException(nameof(http));
        }

        /// <inheritdoc/>
        public async Task<T> GetAsync<T>(string url, CancellationToken ct = default)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(url);

            var response = await _http.GetAsync(url, ct).ConfigureAwait(false);

            await EnsureSuccessAsync(response, ct).ConfigureAwait(false);

            return await DeserializeAsync<T>(response, ct).ConfigureAwait(false);
        }

        /// <inheritdoc/>
        public async Task<T> PostAsync<T>(string url, object body, CancellationToken ct = default)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(url);

            ArgumentNullException.ThrowIfNull(body);

            var response = await _http.PostAsJsonAsync(url, body, JsonOptions, ct).ConfigureAwait(false);

            await EnsureSuccessAsync(response, ct).ConfigureAwait(false);

            return await DeserializeAsync<T>(response, ct).ConfigureAwait(false);
        }

        /// <inheritdoc/>
        public async Task<T> PutAsync<T>(string url, object body, CancellationToken ct = default)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(url);

            ArgumentNullException.ThrowIfNull(body);


            var response = await _http.PutAsJsonAsync(url, body, JsonOptions, ct).ConfigureAwait(false);

            await EnsureSuccessAsync(response, ct).ConfigureAwait(false);

            return await DeserializeAsync<T>(response, ct).ConfigureAwait(false);
        }

        /// <inheritdoc/>
        public async Task<T> PatchAsync<T>(string url, object body, CancellationToken ct = default)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(url);

            ArgumentNullException.ThrowIfNull(body);

            var response = await _http.PatchAsJsonAsync(url, body, JsonOptions, ct).ConfigureAwait(false);

            await EnsureSuccessAsync(response, ct).ConfigureAwait(false);

            return await DeserializeAsync<T>(response, ct).ConfigureAwait(false);
        }

        /// <inheritdoc/>
        public async Task DeleteAsync(string url, CancellationToken ct = default)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(url);

            var response = await _http.DeleteAsync(url, ct).ConfigureAwait(false);

            await EnsureSuccessAsync(response, ct).ConfigureAwait(false);
        }

        // -------------------------------------------------------------------------
        // Private Helpers
        // -------------------------------------------------------------------------

        private async Task EnsureSuccessAsync(HttpResponseMessage response, CancellationToken ct)
        {
            if (response.IsSuccessStatusCode) return;

            ApiErrorResponse? error = null;

            try
            {
                error = await response.Content
                    .ReadFromJsonAsync<ApiErrorResponse>(cancellationToken: ct)
                    .ConfigureAwait(false);
            }
            catch { /* response ليس JSON */ }

            throw new ApiException(response.StatusCode, error);
        }

        private static async Task<T> DeserializeAsync<T>(HttpResponseMessage response, CancellationToken ct)
        {
            var result = await response.Content .ReadFromJsonAsync<T>(JsonOptions, ct) .ConfigureAwait(false);

            return result ?? throw new ApiException(
                response.StatusCode,
                new ApiErrorResponse
                {
                    Success = false,
                    Message = $"Response deserialization returned null for type '{typeof(T).Name}'.",
                    ErrorCode = response.StatusCode.ToString(),
                });
        }
    }
}
