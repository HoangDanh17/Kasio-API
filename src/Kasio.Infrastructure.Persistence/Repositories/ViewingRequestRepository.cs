using Kasio.Domain.Listings;
using Kasio.Domain.Repositories;
using Kasio.Domain.Tenants;
using Microsoft.EntityFrameworkCore;

namespace Kasio.Infrastructure.Persistence.Repositories;

public sealed class ViewingRequestRepository(KasioDbContext dbContext) : IViewingRequestRepository
{
    public Task AddAsync(ViewingRequest request, CancellationToken cancellationToken = default)
    {
        dbContext.ViewingRequests.Add(request);
        return Task.CompletedTask;
    }

    public Task<ViewingRequest?> GetByIdForTenantAsync(
        ViewingRequestId id, TenantId tenantId, CancellationToken cancellationToken = default) =>
        dbContext.ViewingRequests.FirstOrDefaultAsync(
            request => request.Id == id && request.TenantId == tenantId, cancellationToken);

    public async Task<IReadOnlyList<ViewingRequest>> GetPageForTenantAsync(
        TenantId tenantId, ViewingRequestStatus? status, Guid? listingId,
        int page, int pageSize, CancellationToken cancellationToken = default)
    {
        var query = FilterTenant(tenantId, status, listingId);

        return await query
            .OrderByDescending(request => request.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);
    }

    public Task<int> CountForTenantAsync(
        TenantId tenantId, ViewingRequestStatus? status, Guid? listingId,
        CancellationToken cancellationToken = default) =>
        FilterTenant(tenantId, status, listingId).CountAsync(cancellationToken);

    private IQueryable<ViewingRequest> FilterTenant(
        TenantId tenantId, ViewingRequestStatus? status, Guid? listingId)
    {
        var query = dbContext.ViewingRequests.AsNoTracking()
            .Where(request => request.TenantId == tenantId);

        if (status is { } value)
            query = query.Where(request => request.Status == value);

        if (listingId is { } targetListingId)
        {
            var listing = new ListingId(targetListingId);
            query = query.Where(request => request.ListingId == listing);
        }

        return query;
    }
}
