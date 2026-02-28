

using Layla.App.Core.DTOs.MainDtos;

namespace LaylaApi.Services.DataCRUD.Interfaces
{
    public interface IUserService
    {
        Task<int> GetCountAsync(CancellationToken ct);
        Task<UserDto?> UpdateAsync(int targetUserId, UpdateUserDto dto, CancellationToken ct);
        Task<UserDto?> UpdateEmailAsync(int targetUserId, string newEmail, CancellationToken ct);
        Task<UserDto?> GetCurrentUserAsync(int id, CancellationToken ct);
        Task<bool> DeleteAsync(int id, CancellationToken ct);
        Task<string> GetUserPreferredLanguage(int userId, CancellationToken ct);
    }
}
