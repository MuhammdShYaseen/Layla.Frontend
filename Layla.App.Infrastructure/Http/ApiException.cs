using Layla.App.Common.GenericResponseModels;
using System.Net;


namespace Layla.App.Infrastructure.Http
{
    public sealed class ApiException : Exception
    {
        public HttpStatusCode StatusCode { get; }
        public ApiErrorResponse? Error { get; }

        public ApiException(HttpStatusCode statusCode, ApiErrorResponse? error)
            : base(error?.Message ?? statusCode.ToString())
        {
            StatusCode = statusCode;
            Error = error;
        }

        public bool IsUnauthorized => StatusCode == HttpStatusCode.Unauthorized;
        public bool IsForbidden => StatusCode == HttpStatusCode.Forbidden;
        public bool IsNotFound => StatusCode == HttpStatusCode.NotFound;
        public bool IsValidation => StatusCode == HttpStatusCode.BadRequest;
        public bool IsServerError => (int)StatusCode >= 500;

        public override string ToString() =>
            $"[{(int)StatusCode} {StatusCode}] {Message}" +
            (Error?.DeveloperMessage is not null ? $"\nDev: {Error.DeveloperMessage}" : string.Empty);
    }
}
