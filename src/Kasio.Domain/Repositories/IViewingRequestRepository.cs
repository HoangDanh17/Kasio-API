using Kasio.Domain.Listings;
using Kasio.Domain.Tenants;

namespace Kasio.Domain.Repositories;

public interface IViewingRequestRepository
{
    Task AddAsync(ViewingRequest request, CancellationToken cancellationToken = default);
    Task<ViewingRequest?> GetByIdForTenantAsync(
        ViewingRequestId id, TenantId tenantId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<ViewingRequest>> GetPageForTenantAsync(
        TenantId tenantId, ViewingRequestStatus? status, Guid? listingId,
        int page, int pageSize, CancellationToken cancellationToken = default);
    Task<int> CountForTenantAsync(
        TenantId tenantId, ViewingRequestStatus? status, Guid? listingId,
        CancellationToken cancellationToken = default);
}
