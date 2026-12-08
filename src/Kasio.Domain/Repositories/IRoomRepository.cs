using Kasio.Domain.Properties;
using Kasio.Domain.Rooms;
using Kasio.Domain.Tenants;

namespace Kasio.Domain.Repositories;

public interface IRoomRepository
{
    Task AddAsync(Room room, CancellationToken cancellationToken = default);
    Task<bool> CodeExistsAsync(
        TenantId tenantId, PropertyId propertyId, string code, CancellationToken cancellationToken = default);
    Task<Room?> GetByIdForTenantAsync(
        RoomId id, TenantId tenantId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Room>> GetPageByPropertyAsync(
        TenantId tenantId, PropertyId propertyId, string? search, RoomStatus? status,
        int page, int pageSize, CancellationToken cancellationToken = default);
    Task<int> CountByPropertyAsync(
        TenantId tenantId, PropertyId propertyId, string? search, RoomStatus? status,
        CancellationToken cancellationToken = default);
}
