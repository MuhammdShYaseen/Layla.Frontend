

using Layla.App.Core.DTOs.AuthDtos;

namespace Layla.App.Interfaces.Auth
{
    public interface IAuthService
    {
        Task<AuthResponse> RegisterAsync(RegisterRequest request, CancellationToken ct);
        Task<bool> VerifyEmailAsync(string token, CancellationToken ct);
        Task<AuthResponse> LoginAsync(LoginRequest request, CancellationToken ct);
        Task<bool> SendPasswordResetAsync(string email, CancellationToken ct);
        Task<bool> ResetPasswordAsync(string token, string newPassword, CancellationToken ct);
    }
}
