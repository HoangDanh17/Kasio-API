using Kasio.Domain.Common;
using Kasio.Domain.Tenants;

namespace Kasio.Domain.Properties.Events;

public sealed record class PropertyUpdatedDomainEvent
    (PropertyId Id,
     TenantId TenantId,
     string Name,
     string Address,
     string Province,
     string Ward,
     IReadOnlyList<string> Amenities,
     string? Rules,
     string? Notes,
     string Status,
     DateTime UpdatedAt,
     DateTime OccurredOnUtc)
    : IDomainEvent
{
    public string EventType => PropertyEventTypes.PropertyUpdated;
}
