using Kasio.Domain.Common;
using Kasio.Domain.Tenants;
using Kasio.Domain.Users;

namespace Kasio.Domain.Leases.Events;

public sealed record class LeaseTemplateCreatedDomainEvent
    (LeaseTemplateId Id,
     LeaseTemplateScope Scope,
     TenantId? TenantId,
     string Code,
     int Version,
     UserId CreatedBy,
     DateTime OccurredOnUtc)
    : IDomainEvent
{
    public string EventType => LeaseTemplateEventTypes.Created;
}
