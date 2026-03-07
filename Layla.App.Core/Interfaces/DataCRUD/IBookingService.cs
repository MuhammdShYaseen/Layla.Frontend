
using Layla.App.Core.DTOs.MainDtos;
using static Layla.App.Core.Enums.BookingEnums;

namespace Layla.App.Interfaces.DataCRUD
{
    public interface IBookingService
    {
        Task<IEnumerable<BookingDto>> GetAllAsync(CancellationToken ct);//
        Task<BookingDto?> GetByIdAsync(int id, CancellationToken ct);//
        Task<IEnumerable<BookingDto>> GetBookingsForOwnerAsync(int ownerId, CancellationToken ct);
        Task<IEnumerable<BookingDto>> GetByUserIdAsync(int userId, CancellationToken ct);
        Task<IEnumerable<BookingDto>> GetByApartmentIdAsync(int apartmentId, CancellationToken ct);
        Task<BookingDto?> UpdateAsync(int bookingId, CreateBookingDto dto, int renterId, bool isAdmin, CancellationToken ct);       
        Task<bool> IsDateAvailableAsync(int apartmentId, DateTime startDate, DateTime endDate, CancellationToken ct);
        Task<BookingDto> AddAsync(CreateBookingDto booking,int UserID, CancellationToken ct);
        Task<BookingDto?> UpdateStatusAsync(int bookingId, BookingStatus newStatus, int actorUserId, bool isAdmin, CancellationToken ct);
        Task<IEnumerable<CalendarEventDto>> GetCalendarAsync(int apartmentId);
        Task<bool> CancelAsync(int id, int renterId, CancellationToken ct);
        Task<bool> DeleteAsync(int id, CancellationToken ct);
        Task<bool> CancelByOwnerAsync(CancellationToken ct, int bookingId, int ownerId, string? reason = null);

    }
}
