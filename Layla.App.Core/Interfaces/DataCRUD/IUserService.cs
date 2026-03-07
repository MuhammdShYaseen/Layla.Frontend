

using Layla.App.Core.DTOs.MainDtos;

namespace LaylaApi.Services.DataCRUD.Interfaces
{
    public interface IUserService
    {
        Task<int> GetCountAsync(CancellationToken ct);
        Task<bool> ExistsByEmailAsync(string email, CancellationToken ct);
        Task<bool> ExistsByPhoneAsync(string phone, CancellationToken ct);
        Task<UserDto?> UpdateAsync(int targetUserId, UpdateUserDto dto, CancellationToken ct);
        Task<UserDto?> UpdateEmailAsync(int targetUserId, string newEmail, CancellationToken ct);
        Task<UserDto?> GetCurrentUserAsync(CancellationToken ct);
        Task<bool> DeleteAsync(CancellationToken ct);
        Task<string> GetUserPreferredLanguage(CancellationToken ct);
    }
}
