using Kasio.Application.Common;
using Kasio.Domain.Invoices;
using Kasio.Domain.Leases;
using Kasio.Domain.Repositories;
using Kasio.Domain.Rooms;
using Kasio.Domain.Tenants;
using Kasio.Domain.Users;
using Microsoft.EntityFrameworkCore;

namespace Kasio.Infrastructure.Persistence.Repositories;

public sealed class InvoiceRepository(KasioDbContext dbContext) : IInvoiceRepository
{
    public Task AddAsync(Invoice invoice, CancellationToken cancellationToken = default)
    {
        dbContext.Invoices.Add(invoice);
        return Task.CompletedTask;
    }

    public Task<Invoice?> GetByIdForTenantAsync(
        InvoiceId id, TenantId tenantId, CancellationToken cancellationToken = default) =>
        dbContext.Invoices.FirstOrDefaultAsync(
            invoice => invoice.Id == id && invoice.TenantId == tenantId, cancellationToken);

    public Task<Invoice?> GetByIdForRenterAsync(
        InvoiceId id, UserId renterId, CancellationToken cancellationToken = default) =>
        (from invoice in dbContext.Invoices
         join lease in dbContext.Leases on invoice.LeaseId equals lease.Id
         where invoice.Id == id && lease.RepresentativeUserId == renterId
         select invoice)
        .FirstOrDefaultAsync(cancellationToken);

    public Task<bool> ExistsForPeriodAsync(
        LeaseId leaseId, int year, int month, CancellationToken cancellationToken = default) =>
        dbContext.Invoices.AsNoTracking().AnyAsync(
            invoice => invoice.LeaseId == leaseId
                && invoice.PeriodYear == year
                && invoice.PeriodMonth == month
                && invoice.Status != InvoiceStatus.Void,
            cancellationToken);

    public async Task<IReadOnlyList<Invoice>> GetPageForTenantAsync(
        TenantId tenantId, InvoiceStatus? status, string? search,
        int? month, int? year, Guid? roomId, int page, int pageSize,
        CancellationToken cancellationToken = default)
    {
        var query = FilterTenant(tenantId, status, search, month, year, roomId);

        return await query
            .OrderByDescending(invoice => invoice.PeriodYear)
            .ThenByDescending(invoice => invoice.PeriodMonth)
            .ThenByDescending(invoice => invoice.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);
    }

    public Task<int> CountForTenantAsync(
        TenantId tenantId, InvoiceStatus? status, string? search,
        int? month, int? year, Guid? roomId, CancellationToken cancellationToken = default) =>
        FilterTenant(tenantId, status, search, month, year, roomId).CountAsync(cancellationToken);

    public async Task<IReadOnlyList<Invoice>> GetPageForRenterAsync(
        UserId renterId, InvoiceStatus? status, string? search,
        int? month, int? year, int page, int pageSize,
        CancellationToken cancellationToken = default)
    {
        var query = FilterRenter(renterId, status, search, month, year);

        return await query
            .OrderByDescending(invoice => invoice.PeriodYear)
            .ThenByDescending(invoice => invoice.PeriodMonth)
            .ThenByDescending(invoice => invoice.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);
    }

    public Task<int> CountForRenterAsync(
        UserId renterId, InvoiceStatus? status, string? search,
        int? month, int? year, CancellationToken cancellationToken = default) =>
        FilterRenter(renterId, status, search, month, year).CountAsync(cancellationToken);

    public async Task<IReadOnlyList<(Guid RoomId, string RoomCode)>> GetRoomsForTenantAsync(
        TenantId tenantId, CancellationToken cancellationToken = default)
    {
        var rows = await dbContext.Invoices.AsNoTracking()
            .Where(invoice => invoice.TenantId == tenantId)
            .Select(invoice => new { invoice.RoomId, invoice.RoomCode })
            .Distinct()
            .OrderBy(row => row.RoomCode)
            .ToListAsync(cancellationToken);

        return rows.Select(row => (row.RoomId.Value, row.RoomCode)).ToList();
    }

    private IQueryable<Invoice> FilterTenant(
        TenantId tenantId, InvoiceStatus? status, string? search,
        int? month, int? year, Guid? roomId)
    {
        var query = dbContext.Invoices.AsNoTracking()
            .Where(invoice => invoice.TenantId == tenantId);

        if (status is { } value)
            query = query.Where(invoice => invoice.Status == value);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = SearchText.ContainsPattern(search);
            query = query.Where(invoice =>
                EF.Functions.ILike(EF.Functions.Unaccent(invoice.RoomCode), term)
                || EF.Functions.ILike(EF.Functions.Unaccent(invoice.RenterFullName), term));
        }

        if (month is { } periodMonth)
            query = query.Where(invoice => invoice.PeriodMonth == periodMonth);

        if (year is { } periodYear)
            query = query.Where(invoice => invoice.PeriodYear == periodYear);

        if (roomId is { } targetRoomId)
            query = query.Where(invoice => invoice.RoomId == new RoomId(targetRoomId));

        return query;
    }

    private IQueryable<Invoice> FilterRenter(
        UserId renterId, InvoiceStatus? status, string? search,
        int? month, int? year)
    {
        var query =
            from invoice in dbContext.Invoices.AsNoTracking()
            join lease in dbContext.Leases.AsNoTracking() on invoice.LeaseId equals lease.Id
            where lease.RepresentativeUserId == renterId
            select invoice;

        if (status is { } value)
            query = query.Where(invoice => invoice.Status == value);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = SearchText.ContainsPattern(search);
            query = query.Where(invoice =>
                EF.Functions.ILike(EF.Functions.Unaccent(invoice.RoomCode), term));
        }

        if (month is { } periodMonth)
            query = query.Where(invoice => invoice.PeriodMonth == periodMonth);

        if (year is { } periodYear)
            query = query.Where(invoice => invoice.PeriodYear == periodYear);

        return query;
    }
}
