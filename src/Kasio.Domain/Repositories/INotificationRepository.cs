using Kasio.Domain.Notifications;
using Kasio.Domain.Users;

namespace Kasio.Domain.Repositories;

public interface INotificationRepository
{
    Task AddAsync(Notification notification, CancellationToken cancellationToken = default);

    Task<(IReadOnlyList<Notification> Items, int TotalCount)> GetPageForUserAsync(
        UserId userId, bool unreadOnly, int page, int pageSize,
        CancellationToken cancellationToken = default);

    Task<int> CountUnreadAsync(UserId userId, CancellationToken cancellationToken = default);

    Task<Notification?> GetByIdForUserAsync(
        NotificationId id, UserId userId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Notification>> GetUnreadForUserAsync(
        UserId userId, CancellationToken cancellationToken = default);
}
