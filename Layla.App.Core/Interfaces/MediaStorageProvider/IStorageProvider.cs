using Layla.App.Core.DTOs.ExternalMediaStorageDtos;


namespace Layla.App.Core.Interfaces.MediaStorageProvider
{
    public interface IStorageProvider
    {
        Task<UploadSignatureDto> CreateUploadSignatureAsync(int apartmentId, CancellationToken ct);
        Task<bool> DeleteAsync(int mediaId, CancellationToken ct);
    }
}
