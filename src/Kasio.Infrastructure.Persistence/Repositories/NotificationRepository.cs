using Kasio.Domain.Notifications;
using Kasio.Domain.Repositories;
using Kasio.Domain.Users;
using Microsoft.EntityFrameworkCore;

namespace Kasio.Infrastructure.Persistence.Repositories;

public sealed class NotificationRepository(KasioDbContext dbContext) : INotificationRepository
{
    public Task AddAsync(Notification notification, CancellationToken cancellationToken = default)
    {
        dbContext.Notifications.Add(notification);
        return Task.CompletedTask;
    }

    public async Task<(IReadOnlyList<Notification> Items, int TotalCount)> GetPageForUserAsync(
        UserId userId, bool unreadOnly, int page, int pageSize,
        CancellationToken cancellationToken = default)
    {
        var query = dbContext.Notifications.AsNoTracking()
            .Where(notification => notification.UserId == userId);

        if (unreadOnly)
            query = query.Where(notification => !notification.IsRead);

        var total = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderByDescending(notification => notification.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return (items, total);
    }

    public Task<int> CountUnreadAsync(
        UserId userId, CancellationToken cancellationToken = default) =>
        dbContext.Notifications.CountAsync(
            notification => notification.UserId == userId && !notification.IsRead,
            cancellationToken);

    public Task<Notification?> GetByIdForUserAsync(
        NotificationId id, UserId userId, CancellationToken cancellationToken = default) =>
        dbContext.Notifications.FirstOrDefaultAsync(
            notification => notification.Id == id && notification.UserId == userId,
            cancellationToken);

    public async Task<IReadOnlyList<Notification>> GetUnreadForUserAsync(
        UserId userId, CancellationToken cancellationToken = default) =>
        await dbContext.Notifications
            .Where(notification => notification.UserId == userId && !notification.IsRead)
            .ToListAsync(cancellationToken);
}
