#pragma warning disable MA0048
using ErrorOr;
using Kasio.Application.Common.Messaging;
using Kasio.Contracts.Common;
using Kasio.Contracts.Notification;
using Kasio.Domain.Repositories;
using Kasio.Domain.Users;
using MediatR;

namespace Kasio.Application.Notifications.Queries.GetNotifications;

public sealed record GetNotificationsQuery(
    Guid UserId,
    bool UnreadOnly,
    int Page,
    int PageSize) : IQuery<PagedResponse<NotificationResponse>>;

public sealed class GetNotificationsQueryHandler(INotificationRepository repository)
    : IRequestHandler<GetNotificationsQuery, ErrorOr<PagedResponse<NotificationResponse>>>
{
    public async Task<ErrorOr<PagedResponse<NotificationResponse>>> Handle(
        GetNotificationsQuery request, CancellationToken cancellationToken)
    {
        var page = Math.Max(1, request.Page);
        var pageSize = Math.Clamp(request.PageSize <= 0 ? 20 : request.PageSize, 1, 100);

        var (items, total) = await repository.GetPageForUserAsync(
            new UserId(request.UserId),
            request.UnreadOnly,
            page,
            pageSize,
            cancellationToken);

        return new PagedResponse<NotificationResponse>(
            page,
            pageSize,
            total,
            items.Select(NotificationMapping.ToResponse).ToList());
    }
}
