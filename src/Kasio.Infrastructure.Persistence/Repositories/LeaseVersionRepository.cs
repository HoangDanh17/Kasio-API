using Kasio.Domain.Leases;
using Kasio.Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Kasio.Infrastructure.Persistence.Repositories;

public sealed class LeaseVersionRepository(KasioDbContext dbContext) : ILeaseVersionRepository
{
    public Task AddAsync(LeaseVersion version, CancellationToken cancellationToken = default)
    {
        dbContext.LeaseVersions.Add(version);
        return Task.CompletedTask;
    }

    public Task<LeaseVersion?> GetLatestForLeaseAsync(
        LeaseId leaseId, CancellationToken cancellationToken = default) =>
        dbContext.LeaseVersions
            .OrderByDescending(version => version.VersionNo)
            .FirstOrDefaultAsync(version => version.LeaseId == leaseId, cancellationToken);

    public async Task<IReadOnlyList<LeaseVersion>> GetForLeaseAsync(
        LeaseId leaseId, CancellationToken cancellationToken = default)
    {
        return await dbContext.LeaseVersions
            .AsNoTracking()
            .Where(version => version.LeaseId == leaseId)
            .OrderBy(version => version.VersionNo)
            .ToListAsync(cancellationToken);
    }
}
