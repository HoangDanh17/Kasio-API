using Kasio.Domain.Leases;
using Kasio.Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Kasio.Infrastructure.Persistence.Repositories;

public sealed class LeaseSignatureRepository(KasioDbContext dbContext) : ILeaseSignatureRepository
{
    public Task AddAsync(LeaseSignature signature, CancellationToken cancellationToken = default)
    {
        dbContext.LeaseSignatures.Add(signature);
        return Task.CompletedTask;
    }

    public async Task<IReadOnlyList<LeaseSignature>> GetForLeaseAsync(
        LeaseId leaseId, CancellationToken cancellationToken = default)
    {
        var versionIds = dbContext.LeaseVersions
            .Where(version => version.LeaseId == leaseId)
            .Select(version => version.Id);

        return await dbContext.LeaseSignatures
            .AsNoTracking()
            .Where(signature => versionIds.Contains(signature.LeaseVersionId))
            .OrderBy(signature => signature.SignedAt)
            .ToListAsync(cancellationToken);
    }
}
