using Kasio.Contracts.Property;
using Kasio.Domain.Properties;
using Kasio.Domain.Tenants;
using Riok.Mapperly.Abstractions;

namespace Kasio.Application.Properties;

[Mapper(RequiredMappingStrategy = RequiredMappingStrategy.Target)]
internal static partial class PropertyMapping
{
    public static partial PropertyResponse ToResponse(Property property);

    private static Guid MapPropertyId(PropertyId id) => id.Value;

    private static Guid MapTenantId(TenantId id) => id.Value;

    private static string MapStatus(PropertyStatus status) => status.ToString();
}
