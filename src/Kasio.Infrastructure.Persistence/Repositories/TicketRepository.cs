using Kasio.Application.Common;
using Kasio.Domain.Repositories;
using Kasio.Domain.Tenants;
using Kasio.Domain.Tickets;
using Kasio.Domain.Users;
using Microsoft.EntityFrameworkCore;

namespace Kasio.Infrastructure.Persistence.Repositories;

public sealed class TicketRepository(KasioDbContext dbContext) : ITicketRepository
{
    public Task AddAsync(Ticket ticket, CancellationToken cancellationToken = default)
    {
        dbContext.Tickets.Add(ticket);
        return Task.CompletedTask;
    }

    public Task<Ticket?> GetByIdAsync(
        TicketId id, CancellationToken cancellationToken = default) =>
        dbContext.Tickets.FirstOrDefaultAsync(ticket => ticket.Id == id, cancellationToken);

    public Task<Ticket?> GetByIdForTenantAsync(
        TicketId id, TenantId tenantId, CancellationToken cancellationToken = default) =>
        dbContext.Tickets.FirstOrDefaultAsync(
            ticket => ticket.Id == id && ticket.TenantId == tenantId, cancellationToken);

    public async Task<IReadOnlyList<Ticket>> GetPageForTenantAsync(
        TenantId tenantId, TicketStatus? status, string? search, int page, int pageSize,
        CancellationToken cancellationToken = default)
    {
        return await FilterTenant(tenantId, status, search)
            .OrderByDescending(ticket => ticket.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);
    }

    public Task<int> CountForTenantAsync(
        TenantId tenantId, TicketStatus? status, string? search,
        CancellationToken cancellationToken = default) =>
        FilterTenant(tenantId, status, search).CountAsync(cancellationToken);

    public async Task<IReadOnlyList<Ticket>> GetPageForRenterAsync(
        UserId renterId, TicketStatus? status, string? search, int page, int pageSize,
        CancellationToken cancellationToken = default)
    {
        return await FilterRenter(renterId, status, search)
            .OrderByDescending(ticket => ticket.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);
    }

    public Task<int> CountForRenterAsync(
        UserId renterId, TicketStatus? status, string? search,
        CancellationToken cancellationToken = default) =>
        FilterRenter(renterId, status, search).CountAsync(cancellationToken);

    public Task AddMessageAsync(
        TicketMessage message, CancellationToken cancellationToken = default)
    {
        dbContext.TicketMessages.Add(message);
        return Task.CompletedTask;
    }

    public async Task<IReadOnlyList<TicketMessage>> GetMessagesAsync(
        TenantId tenantId, TicketId ticketId, CancellationToken cancellationToken = default)
    {
        return await dbContext.TicketMessages.AsNoTracking()
            .Where(message => message.TenantId == tenantId && message.TicketId == ticketId)
            .OrderBy(message => message.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    private IQueryable<Ticket> FilterTenant(
        TenantId tenantId, TicketStatus? status, string? search)
    {
        var query = dbContext.Tickets.AsNoTracking()
            .Where(ticket => ticket.TenantId == tenantId);

        return ApplyFilters(query, status, search);
    }

    private IQueryable<Ticket> FilterRenter(
        UserId renterId, TicketStatus? status, string? search)
    {
        var query = dbContext.Tickets.AsNoTracking()
            .Where(ticket => ticket.RequesterUserId == renterId);

        return ApplyFilters(query, status, search);
    }

    private static IQueryable<Ticket> ApplyFilters(
        IQueryable<Ticket> query, TicketStatus? status, string? search)
    {
        if (status is { } value)
            query = query.Where(ticket => ticket.Status == value);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = SearchText.ContainsPattern(search);
            query = query.Where(ticket =>
                EF.Functions.ILike(EF.Functions.Unaccent(ticket.RoomCode), term)
                || EF.Functions.ILike(EF.Functions.Unaccent(ticket.Title), term));
        }

        return query;
    }
}
