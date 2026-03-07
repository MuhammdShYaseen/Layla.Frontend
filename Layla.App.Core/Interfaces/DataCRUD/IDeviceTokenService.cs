using Layla.App.Core.DTOs.MainDtos;


namespace Layla.App.Core.Interfaces.DataCRUD
{
    public interface IDeviceTokenService
    {
        Task<IEnumerable<DeviceTokenDto>> GetDeviceTokenAsync(CancellationToken ct);
        Task<DeviceTokenDto> UpsertAsync(DeviceTokenUpsertDto dto, CancellationToken ct);
        Task<bool> DeleteAsync(int id, CancellationToken ct);
    }
}
