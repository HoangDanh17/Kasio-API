using Kasio.Domain.Tenants;
using Kasio.Domain.Tickets;
using Kasio.Domain.Users;

namespace Kasio.Domain.Repositories;

public interface ITicketRepository
{
    Task AddAsync(Ticket ticket, CancellationToken cancellationToken = default);
    Task<Ticket?> GetByIdAsync(TicketId id, CancellationToken cancellationToken = default);
    Task<Ticket?> GetByIdForTenantAsync(
        TicketId id, TenantId tenantId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Ticket>> GetPageForTenantAsync(
        TenantId tenantId, TicketStatus? status, string? search, int page, int pageSize,
        CancellationToken cancellationToken = default);
    Task<int> CountForTenantAsync(
        TenantId tenantId, TicketStatus? status, string? search,
        CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Ticket>> GetPageForRenterAsync(
        UserId renterId, TicketStatus? status, string? search, int page, int pageSize,
        CancellationToken cancellationToken = default);
    Task<int> CountForRenterAsync(
        UserId renterId, TicketStatus? status, string? search,
        CancellationToken cancellationToken = default);
    Task AddMessageAsync(TicketMessage message, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<TicketMessage>> GetMessagesAsync(
        TenantId tenantId, TicketId ticketId, CancellationToken cancellationToken = default);
}
