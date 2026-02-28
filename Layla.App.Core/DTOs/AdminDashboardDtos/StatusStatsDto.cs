using static Layla.App.Core.Enums.BookingEnums;

namespace Layla.App.Core.DTOs.AdminDashboardDtos
{
    public class StatusStatsDto
    {
        public BookingStatus Status { get; set; }
        public int Count { get; set; }
    }
}
