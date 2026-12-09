using Kasio.Contracts.Notification;
using Kasio.Domain.Notifications;

namespace Kasio.Application.Notifications;

internal static class NotificationMapping
{
    public static NotificationResponse ToResponse(this Notification notification) =>
        new(
            notification.Id.Value,
            notification.Type,
            notification.Title,
            notification.Body,
            notification.Link,
            notification.IsRead,
            notification.CreatedAt,
            notification.ReadAt);
}
