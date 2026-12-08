using Kasio.Domain.Leases;
using Kasio.Domain.Repositories;
using Kasio.Domain.Rooms;
using Kasio.Domain.Tenants;
using Kasio.Application.Common;
using Kasio.Domain.Users;
using Microsoft.EntityFrameworkCore;

namespace Kasio.Infrastructure.Persistence.Repositories;

public sealed class LeaseRepository(KasioDbContext dbContext) : ILeaseRepository
{
    public Task AddAsync(Lease lease, CancellationToken cancellationToken = default)
    {
        dbContext.Leases.Add(lease);
        return Task.CompletedTask;
    }

    public Task<Lease?> GetByIdForTenantAsync(
        LeaseId id, TenantId tenantId, CancellationToken cancellationToken = default) =>
        dbContext.Leases.FirstOrDefaultAsync(
            lease => lease.Id == id && lease.TenantId == tenantId, cancellationToken);

    public Task<Lease?> GetByIdForRenterAsync(
        LeaseId id, UserId renterId, CancellationToken cancellationToken = default) =>
        dbContext.Leases.FirstOrDefaultAsync(
            lease => lease.Id == id && lease.RepresentativeUserId == renterId, cancellationToken);

    public Task<Lease?> GetByInvitationHashAsync(
        string tokenHash, CancellationToken cancellationToken = default) =>
        dbContext.Leases.FirstOrDefaultAsync(
            lease => lease.InvitationTokenHash == tokenHash, cancellationToken);

    public Task<bool> HasActiveForRoomAsync(
        RoomId roomId, CancellationToken cancellationToken = default) =>
        dbContext.Leases.AnyAsync(
            lease => lease.RoomId == roomId && lease.Status == LeaseStatus.Active,
            cancellationToken);

    public async Task<IReadOnlyList<Lease>> GetPageForTenantAsync(
        TenantId tenantId, LeaseStatus? status, string? search, int page, int pageSize,
        CancellationToken cancellationToken = default)
    {
        var query = FilterTenant(tenantId, status, search);

        return await query
            .OrderByDescending(lease => lease.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);
    }

    public Task<int> CountForTenantAsync(
        TenantId tenantId, LeaseStatus? status, string? search,
        CancellationToken cancellationToken = default) =>
        FilterTenant(tenantId, status, search).CountAsync(cancellationToken);

    private IQueryable<Lease> FilterTenant(
        TenantId tenantId, LeaseStatus? status, string? search)
    {
        var query = dbContext.Leases.AsNoTracking()
            .Where(lease => lease.TenantId == tenantId);

        if (status is { } value)
            query = query.Where(lease => lease.Status == value);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = SearchText.ContainsPattern(search);
            query = query.Where(lease =>
                EF.Functions.ILike(EF.Functions.Unaccent(lease.RenterFullName), term)
                || EF.Functions.ILike(EF.Functions.Unaccent(lease.RenterEmail), term)
                || EF.Functions.ILike(lease.RenterPhone, term));
        }

        return query;
    }

    public async Task<IReadOnlyList<Lease>> GetPageForRenterAsync(
        UserId renterId, int page, int pageSize, CancellationToken cancellationToken = default)
    {
        return await dbContext.Leases.AsNoTracking()
            .Where(lease => lease.RepresentativeUserId == renterId)
            .OrderByDescending(lease => lease.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);
    }

    public Task<int> CountForRenterAsync(
        UserId renterId, CancellationToken cancellationToken = default) =>
        dbContext.Leases.AsNoTracking()
            .CountAsync(lease => lease.RepresentativeUserId == renterId, cancellationToken);
}
