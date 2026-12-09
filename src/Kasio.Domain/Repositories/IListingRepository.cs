using Kasio.Domain.Listings;
using Kasio.Domain.Rooms;
using Kasio.Domain.Tenants;

namespace Kasio.Domain.Repositories;

public interface IListingRepository
{
    Task AddAsync(Listing listing, CancellationToken cancellationToken = default);
    Task<Listing?> GetByIdAsync(ListingId id, CancellationToken cancellationToken = default);
    Task<Listing?> GetByIdForTenantAsync(
        ListingId id, TenantId tenantId, CancellationToken cancellationToken = default);
    Task<bool> ExistsActiveForRoomAsync(
        RoomId roomId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Listing>> GetPageForTenantAsync(
        TenantId tenantId, ListingStatus? status, string? search, Guid? roomId,
        int page, int pageSize, CancellationToken cancellationToken = default);
    Task<int> CountForTenantAsync(
        TenantId tenantId, ListingStatus? status, string? search, Guid? roomId,
        CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Listing>> GetModerationQueueAsync(
        int page, int pageSize, CancellationToken cancellationToken = default);
    Task<int> CountModerationQueueAsync(CancellationToken cancellationToken = default);
}
