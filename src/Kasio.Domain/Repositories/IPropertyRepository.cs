using Kasio.Domain.Properties;
using Kasio.Domain.Tenants;

namespace Kasio.Domain.Repositories;

public interface IPropertyRepository
{
    Task AddAsync(Property property, CancellationToken cancellationToken = default);
    Task<Property?> GetByIdForTenantAsync(
        PropertyId id, TenantId tenantId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Property>> GetByTenantAsync(TenantId tenantId, CancellationToken cancellationToken = default);
}
