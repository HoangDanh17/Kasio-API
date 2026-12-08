using Kasio.Domain.Leases;

namespace Kasio.Domain.Repositories;

public interface ILeaseSignatureRepository
{
    Task AddAsync(LeaseSignature signature, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<LeaseSignature>> GetForLeaseAsync(
        LeaseId leaseId, CancellationToken cancellationToken = default);
}
