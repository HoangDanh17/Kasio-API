using Kasio.Domain.Invoices;
using Kasio.Domain.Leases;
using Kasio.Domain.Tenants;
using Kasio.Domain.Users;

namespace Kasio.Domain.Repositories;

public interface IInvoiceRepository
{
    Task AddAsync(Invoice invoice, CancellationToken cancellationToken = default);
    Task<Invoice?> GetByIdForTenantAsync(
        InvoiceId id, TenantId tenantId, CancellationToken cancellationToken = default);
    Task<Invoice?> GetByIdForRenterAsync(
        InvoiceId id, UserId renterId, CancellationToken cancellationToken = default);
    Task<bool> ExistsForPeriodAsync(
        LeaseId leaseId, int year, int month, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Invoice>> GetPageForTenantAsync(
        TenantId tenantId, InvoiceStatus? status, string? search,
        int? month, int? year, Guid? roomId, int page, int pageSize,
        CancellationToken cancellationToken = default);
    Task<int> CountForTenantAsync(
        TenantId tenantId, InvoiceStatus? status, string? search,
        int? month, int? year, Guid? roomId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Invoice>> GetPageForRenterAsync(
        UserId renterId, InvoiceStatus? status, string? search,
        int? month, int? year, int page, int pageSize,
        CancellationToken cancellationToken = default);
    Task<int> CountForRenterAsync(
        UserId renterId, InvoiceStatus? status, string? search,
        int? month, int? year, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<(Guid RoomId, string RoomCode)>> GetRoomsForTenantAsync(
        TenantId tenantId, CancellationToken cancellationToken = default);
}
