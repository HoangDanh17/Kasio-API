using Kasio.Domain.Properties;
using Kasio.Domain.Repositories;
using Kasio.Domain.Tenants;
using Microsoft.EntityFrameworkCore;

namespace Kasio.Infrastructure.Persistence.Repositories;

public sealed class PropertyRepository(KasioDbContext dbContext) : IPropertyRepository
{
    public Task AddAsync(Property property, CancellationToken cancellationToken = default)
    {
        dbContext.Properties.Add(property);
        return Task.CompletedTask;
    }

    public Task<Property?> GetByIdForTenantAsync(
        PropertyId id, TenantId tenantId, CancellationToken cancellationToken = default)
    {
        return dbContext.Properties
            .AsNoTracking()
            .FirstOrDefaultAsync(
                property => property.Id == id && property.TenantId == tenantId,
                cancellationToken);
    }

    public async Task<IReadOnlyList<Property>> GetByTenantAsync(
        TenantId tenantId, CancellationToken cancellationToken = default)
    {
        return await dbContext.Properties.AsNoTracking()
            .Where(property => property.TenantId == tenantId)
            .OrderBy(property => property.Name)
            .ToListAsync(cancellationToken);
    }
}
