using Kasio.Application.Common;
using Kasio.Domain.Listings;
using Kasio.Domain.Repositories;
using Kasio.Domain.Rooms;
using Kasio.Domain.Tenants;
using Microsoft.EntityFrameworkCore;

namespace Kasio.Infrastructure.Persistence.Repositories;

public sealed class ListingRepository(KasioDbContext dbContext) : IListingRepository
{
    public Task AddAsync(Listing listing, CancellationToken cancellationToken = default)
    {
        dbContext.Listings.Add(listing);
        return Task.CompletedTask;
    }

    public Task<Listing?> GetByIdAsync(
        ListingId id, CancellationToken cancellationToken = default) =>
        QueryWithRevisions().FirstOrDefaultAsync(listing => listing.Id == id, cancellationToken);

    public Task<Listing?> GetByIdForTenantAsync(
        ListingId id, TenantId tenantId, CancellationToken cancellationToken = default) =>
        QueryWithRevisions().FirstOrDefaultAsync(
            listing => listing.Id == id && listing.TenantId == tenantId, cancellationToken);

    public Task<bool> ExistsActiveForRoomAsync(
        RoomId roomId, CancellationToken cancellationToken = default) =>
        dbContext.Listings.AsNoTracking().AnyAsync(
            listing => listing.RoomId == roomId && listing.Status != ListingStatus.Closed,
            cancellationToken);

    public async Task<IReadOnlyList<Listing>> GetPageForTenantAsync(
        TenantId tenantId, ListingStatus? status, string? search, Guid? roomId,
        int page, int pageSize, CancellationToken cancellationToken = default)
    {
        var query = FilterTenant(tenantId, status, search, roomId);

        return await query
            .OrderByDescending(listing => listing.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);
    }

    public Task<int> CountForTenantAsync(
        TenantId tenantId, ListingStatus? status, string? search, Guid? roomId,
        CancellationToken cancellationToken = default) =>
        FilterTenant(tenantId, status, search, roomId).CountAsync(cancellationToken);

    public async Task<IReadOnlyList<Listing>> GetModerationQueueAsync(
        int page, int pageSize, CancellationToken cancellationToken = default)
    {
        return await QueryWithRevisions()
            .Where(listing => listing.PendingRevisionId != null
                && listing.Status != ListingStatus.Closed)
            .OrderBy(listing => listing.UpdatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);
    }

    public Task<int> CountModerationQueueAsync(CancellationToken cancellationToken = default) =>
        dbContext.Listings.AsNoTracking().CountAsync(
            listing => listing.PendingRevisionId != null
                && listing.Status != ListingStatus.Closed,
            cancellationToken);

    private IQueryable<Listing> QueryWithRevisions() =>
        dbContext.Listings
            .Include(listing => listing.Revisions)
            .ThenInclude(revision => revision.Photos)
            .AsSplitQuery();

    private IQueryable<Listing> FilterTenant(
        TenantId tenantId, ListingStatus? status, string? search, Guid? roomId)
    {
        var query = QueryWithRevisions().Where(listing => listing.TenantId == tenantId);

        if (status is { } value)
            query = query.Where(listing => listing.Status == value);

        if (roomId is { } targetRoomId)
        {
            var room = new RoomId(targetRoomId);
            query = query.Where(listing => listing.RoomId == room);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = SearchText.ContainsPattern(search);
            query = query.Where(listing => listing.Revisions.Any(
                revision => EF.Functions.ILike(EF.Functions.Unaccent(revision.Title), term)));
        }

        return query;
    }
}
