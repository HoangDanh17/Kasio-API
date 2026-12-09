#pragma warning disable MA0048
using ErrorOr;
using Kasio.Application.Notifications;
using Kasio.Contracts.Notification;
using Kasio.Domain.Notifications;
using Kasio.Domain.Repositories;
using Kasio.Domain.Users;
using MediatR;

namespace Kasio.Application.Notifications.Commands.MarkNotificationsRead;

public sealed record MarkNotificationReadCommand(Guid NotificationId, Guid UserId)
    : Common.Messaging.ICommand<NotificationResponse>;

public sealed record MarkAllNotificationsReadCommand(Guid UserId)
    : Common.Messaging.ICommand<int>;

public sealed class MarkNotificationReadCommandHandler(INotificationRepository repository)
    : IRequestHandler<MarkNotificationReadCommand, ErrorOr<NotificationResponse>>
{
    public async Task<ErrorOr<NotificationResponse>> Handle(
        MarkNotificationReadCommand request, CancellationToken cancellationToken)
    {
        var notification = await repository.GetByIdForUserAsync(
            new NotificationId(request.NotificationId),
            new UserId(request.UserId),
            cancellationToken);

        if (notification is null)
            return Error.NotFound("Notification.NotFound", "Không tìm thấy thông báo.");

        notification.MarkRead(DateTime.UtcNow);

        return notification.ToResponse();
    }
}

public sealed class MarkAllNotificationsReadCommandHandler(INotificationRepository repository)
    : IRequestHandler<MarkAllNotificationsReadCommand, ErrorOr<int>>
{
    public async Task<ErrorOr<int>> Handle(
        MarkAllNotificationsReadCommand request, CancellationToken cancellationToken)
    {
        var unread = await repository.GetUnreadForUserAsync(
            new UserId(request.UserId), cancellationToken);

        var now = DateTime.UtcNow;

        foreach (var notification in unread)
            notification.MarkRead(now);

        return unread.Count;
    }
}
