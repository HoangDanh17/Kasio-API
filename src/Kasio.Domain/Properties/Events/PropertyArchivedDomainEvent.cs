using Kasio.Domain.Common;
using Kasio.Domain.Tenants;

namespace Kasio.Domain.Properties.Events;

public sealed record class PropertyArchivedDomainEvent
    (PropertyId Id, TenantId TenantId, DateTime ArchivedAt, DateTime OccurredOnUtc)
    : IDomainEvent
{
    public string EventType => PropertyEventTypes.PropertyArchived;
}
