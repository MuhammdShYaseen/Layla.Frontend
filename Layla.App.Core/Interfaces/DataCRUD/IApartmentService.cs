using Layla.App.Core.DTOs.MainDtos;
namespace Layla.App.Interfaces.DataCRUD
{
    public interface IApartmentService
    {
        Task<PagedResult<ApartmentDto>> GetAllAsync(CancellationToken ct);
        Task<ApartmentDto> GetByIdAsync(int id, CancellationToken ct);
        Task<IEnumerable<ApartmentDto>> GetByOwnerIdAsync(int id, CancellationToken ct);
        Task<IEnumerable<ApartmentDto>> SearchAsync(string keyword, CancellationToken ct);
        Task<ApartmentDto> AddAsync(CreateApartmentDto dto, CancellationToken ct);
        Task<ApartmentDto?> UpdateAsync(int id, CreateApartmentDto dto, CancellationToken ct);
        Task<IEnumerable<ApartmentDto>> GetNearbyAsync(double userLat, double userLng, double maxDistanceKm, CancellationToken ct = default);
        Task<bool> DeleteAsync(int id, CancellationToken ct);
        Task<PagedResult<ApartmentDto>> GetTopBookedApartmentsAsync(CancellationToken ct = default, int pageNumber = 1, int pageSize = 10);
        Task<PagedResult<ApartmentDto>> GetTopRatedApartmentsAsync(CancellationToken ct = default, int pageNumber = 1, int pageSize = 10);
    }
}
