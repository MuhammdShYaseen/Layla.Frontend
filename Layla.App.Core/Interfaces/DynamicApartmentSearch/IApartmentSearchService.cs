

using Layla.App.Core.DTOs.MainDtos;

namespace Layla.App.Core.Interfaces.DynamicApartmentSearch
{
    public interface IApartmentSearchService
    {
        Task<PagedResult<ApartmentDto>> SearchAsync(ApartmentSearchRequestDto request, CancellationToken ct);
    }
}
