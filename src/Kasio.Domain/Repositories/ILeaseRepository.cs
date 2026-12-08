using Kasio.Domain.Leases;
using Kasio.Domain.Rooms;
using Kasio.Domain.Tenants;
using Kasio.Domain.Users;

namespace Kasio.Domain.Repositories;

public interface ILeaseRepository
{
    Task AddAsync(Lease lease, CancellationToken cancellationToken = default);
    Task<Lease?> GetByIdForTenantAsync(
        LeaseId id, TenantId tenantId, CancellationToken cancellationToken = default);
    Task<Lease?> GetByIdForRenterAsync(
        LeaseId id, UserId renterId, CancellationToken cancellationToken = default);
    Task<Lease?> GetByInvitationHashAsync(
        string tokenHash, CancellationToken cancellationToken = default);
    Task<bool> HasActiveForRoomAsync(RoomId roomId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Lease>> GetPageForTenantAsync(
        TenantId tenantId, LeaseStatus? status, string? search, int page, int pageSize,
        CancellationToken cancellationToken = default);
    Task<int> CountForTenantAsync(
        TenantId tenantId, LeaseStatus? status, string? search,
        CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Lease>> GetPageForRenterAsync(
        UserId renterId, int page, int pageSize, CancellationToken cancellationToken = default);
    Task<int> CountForRenterAsync(UserId renterId, CancellationToken cancellationToken = default);
}
