using Kasio.Domain.Repositories;
using Kasio.Domain.Tenants;
using Microsoft.EntityFrameworkCore;

namespace Kasio.Infrastructure.Persistence.Repositories;

public sealed class TenantRepository(KasioDbContext dbContext) : ITenantRepository
{
    public Task AddAsync(Tenant tenant, CancellationToken cancellationToken = default)
    {
        dbContext.Tenants.Add(tenant);
        return Task.CompletedTask;
    }

    public Task<Tenant?> GetByIdAsync(TenantId id, CancellationToken cancellationToken = default)
        => dbContext.Tenants.FirstOrDefaultAsync(t => t.Id == id, cancellationToken);
}
