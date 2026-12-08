using Kasio.Domain.Common;
using Kasio.Domain.Users;

namespace Kasio.Domain.Tenants.Events;

public sealed record class TenantOwnerAssignedDomainEvent
    (TenantId TenantId, UserId OwnerUserId, DateTime OccurredOnUtc) : IDomainEvent
{
    public string EventType => TenantEventTypes.TenantOwnerAssigned;
}
