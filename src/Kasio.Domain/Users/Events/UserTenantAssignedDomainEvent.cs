using Kasio.Domain.Common;
using Kasio.Domain.Tenants;

namespace Kasio.Domain.Users.Events;

public sealed record class UserTenantAssignedDomainEvent
    (UserId UserId, TenantId TenantId, DateTime OccurredOnUtc) : IDomainEvent
{
    public string EventType => UserEventTypes.UserTenantAssigned;
}
