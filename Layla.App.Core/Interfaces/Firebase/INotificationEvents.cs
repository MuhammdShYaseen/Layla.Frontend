using Layla.App.Core.DTOs.Firebase;


namespace Layla.App.Core.Interfaces.Firebase
{
    public interface INotificationEvents
    {
        event Action<NotificationPayload>? NotificationReceived;

        event Action<NotificationPayload>? NotificationOpened;
    }
}
