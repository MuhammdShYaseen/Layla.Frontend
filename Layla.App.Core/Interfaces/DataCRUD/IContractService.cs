

using Layla.App.Core.DTOs.MainDtos;

namespace LaylaApi.Services.DataCRUD.Interfaces
{
    public interface IContractService
    {
        Task<IEnumerable<ContractDto>> GetAllAsync(CancellationToken ct);
        Task<ContractDto> GetByIdAsync(int id, int userId, bool isAdmin, CancellationToken ct);
        Task<ContractDto> UpdateAsync(int id, CreateContractDto dto, CancellationToken ct);
        Task<ContractDto> UpdateEntityAsync(CreateContractDto contract);
        Task<ContractDto> SignContractAsync(int Id, CancellationToken ct);
        Task<ContractDto> GenerateContractAsync(int userId, ContractCreateDto model, bool isAdmin, CancellationToken ct);
        Task<bool> DeleteAsync(int id, int userId, bool isAdmin, CancellationToken ct);
        Task<ContractDto> GetByBookingIdAsync(int bookingId,int userId,bool isAdmin, CancellationToken ct);
    }
}
