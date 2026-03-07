

using Layla.App.Core.DTOs.Firebase;

namespace Layla.App.Core.Interfaces.Firebase
{
    public interface INotificationHandler
    {
        Task HandleAsync(NotificationPayload payload, CancellationToken ct);
    }
}
