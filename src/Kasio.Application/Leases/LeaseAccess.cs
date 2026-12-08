using ErrorOr;
using Kasio.Domain.Repositories;
using Kasio.Domain.Roles;
using Kasio.Domain.Users;

namespace Kasio.Application.Leases;

public sealed class LeaseAccess(
    IUserRepository userRepository,
    IRoleRepository roleRepository)
{
    public async Task<ErrorOr<LeaseActor>> LoadAsync(
        Guid actorUserId, CancellationToken cancellationToken)
    {
        var actor = await userRepository.GetByIdAsync(new UserId(actorUserId), cancellationToken);

        if (actor is null)
            return UserErrors.ActorNotFound;

        if (!actor.IsActive)
            return UserErrors.AccountDisabled;

        if (actor.TenantId is not { } tenantId)
            return UserErrors.NoTenant;

        var role = await roleRepository.GetByIdAsync(actor.RoleId, cancellationToken);

        if (role is null)
            return RoleErrors.NotFound;

        return new LeaseActor(actor, role, tenantId);
    }
}
