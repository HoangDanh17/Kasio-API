using Kasio.Domain.Leases;
using Kasio.Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Kasio.Infrastructure.Persistence.Repositories;

public sealed class LeaseRevisionRepository(KasioDbContext dbContext) : ILeaseRevisionRepository
{
    public Task AddAsync(LeaseRevision revision, CancellationToken cancellationToken = default)
    {
        dbContext.LeaseRevisions.Add(revision);
        return Task.CompletedTask;
    }

    public async Task<IReadOnlyList<LeaseRevision>> GetForLeaseAsync(
        LeaseId leaseId, CancellationToken cancellationToken = default)
    {
        return await dbContext.LeaseRevisions
            .AsNoTracking()
            .Where(revision => revision.LeaseId == leaseId)
            .OrderBy(revision => revision.RevisionNo)
            .ToListAsync(cancellationToken);
    }
}
