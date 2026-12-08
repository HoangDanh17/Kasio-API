using DotNetCore.CAP;
using Kasio.Application.Common.Interfaces;
using Kasio.Domain.Common;
using Microsoft.EntityFrameworkCore.Storage;

namespace Kasio.Infrastructure.Persistence.Common;

public class UnitOfWork(
    KasioDbContext context,
    ICapPublisher capPublisher,
    ICurrentUser currentUser) : IUnitOfWork, IAsyncDisposable
{
    private IDbContextTransaction? _transaction;

    public async Task BeginTransactionAsync(CancellationToken cancellationToken = default)
    {
        if (_transaction is not null)
            throw new InvalidOperationException("Transaction đã được bắt đầu.");

        _transaction = await context.Database.BeginTransactionAsync(capPublisher, autoCommit: false, cancellationToken);
    }

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        var ownsTransaction = _transaction is null;
        if (ownsTransaction)
            await BeginTransactionAsync(cancellationToken);

        try
        {
            var aggregates = context.ChangeTracker
                .Entries<IAggregateRoot>()
                .Select(e => e.Entity)
                .Where(a => a.DomainEvents.Count > 0)
                .ToList();

            foreach (var aggregate in aggregates)
            {
                foreach (var domainEvent in aggregate.DomainEvents.ToList())
                {
                    // CAP giữ header qua outbox/retry; audit dùng các header này.
                    var headers = new Dictionary<string, string?>(StringComparer.Ordinal)
                    {
                        ["audit_message_id"] = Guid.NewGuid().ToString()
                    };

                    if (currentUser.UserId is { } actorId)
                        headers["actor_user_id"] = actorId.ToString();

                    await capPublisher.PublishAsync(
                        domainEvent.EventType, domainEvent, headers, cancellationToken);
                }
            }

            var result = await context.SaveChangesAsync(cancellationToken);

            // Chỉ xóa event sau khi lưu thành công
            foreach (var aggregate in aggregates)
                aggregate.ClearDomainEvents();

            if (ownsTransaction)
                await CommitAsync(cancellationToken);

            return result;
        }
        catch
        {
            if (ownsTransaction)
                await RollbackAsync(CancellationToken.None);
            throw;
        }
    }

    public async Task CommitAsync(CancellationToken cancellationToken = default)
    {
        if (_transaction is null) return;

        try
        {
            await _transaction.CommitAsync(cancellationToken);
        }
        finally
        {
            await DisposeTransactionAsync();
        }
    }

    public async Task RollbackAsync(CancellationToken cancellationToken = default)
    {
        if (_transaction is null) return;

        try
        {
            await _transaction.RollbackAsync(cancellationToken);
        }
        finally
        {
            await DisposeTransactionAsync();
        }
    }

    public async ValueTask DisposeAsync() => await DisposeTransactionAsync();

    private async Task DisposeTransactionAsync()
    {
        if (_transaction is null) return;

        await _transaction.DisposeAsync();
        _transaction = null;
    }
}
