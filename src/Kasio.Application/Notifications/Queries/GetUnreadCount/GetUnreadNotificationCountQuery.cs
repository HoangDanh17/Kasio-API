#pragma warning disable MA0048
using ErrorOr;
using Kasio.Application.Common.Messaging;
using Kasio.Contracts.Notification;
using Kasio.Domain.Repositories;
using Kasio.Domain.Users;
using MediatR;

namespace Kasio.Application.Notifications.Queries.GetUnreadCount;

public sealed record GetUnreadNotificationCountQuery(Guid UserId)
    : IQuery<UnreadNotificationCountResponse>;

public sealed class GetUnreadNotificationCountQueryHandler(INotificationRepository repository)
    : IRequestHandler<GetUnreadNotificationCountQuery, ErrorOr<UnreadNotificationCountResponse>>
{
    public async Task<ErrorOr<UnreadNotificationCountResponse>> Handle(
        GetUnreadNotificationCountQuery request, CancellationToken cancellationToken)
    {
        var count = await repository.CountUnreadAsync(
            new UserId(request.UserId), cancellationToken);

        return new UnreadNotificationCountResponse(count);
    }
}
