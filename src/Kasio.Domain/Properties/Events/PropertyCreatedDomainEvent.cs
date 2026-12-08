using Kasio.Domain.Common;
using Kasio.Domain.Tenants;

namespace Kasio.Domain.Properties.Events;

public sealed record class PropertyCreatedDomainEvent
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
     DateTime CreatedAt,
     DateTime OccurredOnUtc)
    : IDomainEvent
{
    public string EventType => PropertyEventTypes.PropertyCreated;
}
