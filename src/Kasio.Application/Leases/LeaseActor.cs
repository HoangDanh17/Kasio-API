using Kasio.Domain.Roles;
using Kasio.Domain.Tenants;
using Kasio.Domain.Users;

namespace Kasio.Application.Leases;

public sealed record LeaseActor(User Actor, Role Role, TenantId TenantId)
{
    public bool IsOwner => string.Equals(Role.Name, RoleNames.Owner, StringComparison.Ordinal);

    public bool IsRenter => string.Equals(Role.Name, RoleNames.Renter, StringComparison.Ordinal);
}
