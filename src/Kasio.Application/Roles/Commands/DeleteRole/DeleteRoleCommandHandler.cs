using ErrorOr;
using Kasio.Domain.Repositories;
using Kasio.Domain.Roles;
using Kasio.Domain.Users;
using MediatR;

namespace Kasio.Application.Roles.Commands.DeleteRole;

public sealed class DeleteRoleCommandHandler(
    IRoleRepository roleRepository,
    IUserRepository userRepository
) : IRequestHandler<DeleteRoleCommand, ErrorOr<Success>>
{
    public async Task<ErrorOr<Success>> Handle(DeleteRoleCommand request, CancellationToken cancellationToken)
    {
        var actor = await userRepository.GetByIdAsync(new UserId(request.ActorUserId), cancellationToken);

        if (actor is null)
            return UserErrors.ActorNotFound;

        if (!actor.IsActive)
            return UserErrors.AccountDisabled;

        var actorRole = await roleRepository.GetByIdAsync(actor.RoleId, cancellationToken);

        if (actorRole is null)
            return RoleErrors.NotFound;

        if (!string.Equals(actorRole.Name, RoleNames.Owner, StringComparison.Ordinal))
            return RoleErrors.OwnerOnly;

        if (actor.TenantId is not { } tenantId)
            return UserErrors.NoTenant;

        var roleId = new RoleId(request.Id);

        var role = await roleRepository.GetByIdAsync(roleId, cancellationToken);
        if (role is null)
            return RoleErrors.NotFound;

        if (RoleNames.IsSystem(role.Name))
            return RoleErrors.SystemRole;

        if (role.TenantId != tenantId)
            return RoleErrors.NotFound;

        if (await userRepository.ExistsRoleInUseAsync(roleId, cancellationToken))
            return RoleErrors.RoleInUse;

        role.Delete();
        await roleRepository.DeleteAsync(role, cancellationToken);

        return Result.Success;
    }
}
