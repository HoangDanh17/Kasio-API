using Kasio.Domain.Leases;

namespace Kasio.Domain.Repositories;

public interface ILeaseVersionRepository
{
    Task AddAsync(LeaseVersion version, CancellationToken cancellationToken = default);
    Task<LeaseVersion?> GetLatestForLeaseAsync(
        LeaseId leaseId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<LeaseVersion>> GetForLeaseAsync(
        LeaseId leaseId, CancellationToken cancellationToken = default);
}
