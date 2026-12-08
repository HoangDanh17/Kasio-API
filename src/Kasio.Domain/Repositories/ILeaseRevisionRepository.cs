using Kasio.Domain.Leases;

namespace Kasio.Domain.Repositories;

public interface ILeaseRevisionRepository
{
    Task AddAsync(LeaseRevision revision, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<LeaseRevision>> GetForLeaseAsync(
        LeaseId leaseId, CancellationToken cancellationToken = default);
}
