using ErrorOr;
using Kasio.Application.Roles;
using Kasio.Contracts.Role;
using Kasio.Domain.Repositories;
using Kasio.Domain.Roles;
using Kasio.Domain.Users;
using MediatR;

namespace Kasio.Application.Roles.Queries.GetRoleById;

public sealed class GetRoleByIdQueryHandler(
    IRoleRepository roleRepository,
    IUserRepository userRepository) : IRequestHandler<GetRoleByIdQuery, ErrorOr<RoleResponse>>
{
    public async Task<ErrorOr<RoleResponse>> Handle(GetRoleByIdQuery request, CancellationToken cancellationToken)
    {
        var actor = await userRepository.GetByIdAsync(new UserId(request.ActorUserId), cancellationToken);

        if (actor is null)
            return UserErrors.ActorNotFound;

        if (!actor.IsActive)
            return UserErrors.AccountDisabled;

        var actorRole = await roleRepository.GetByIdAsync(actor.RoleId, cancellationToken);

        if (actorRole is null)
            return RoleErrors.NotFound;

        var role = await roleRepository.GetByIdAsync(new RoleId(request.Id), cancellationToken);
        if (role is null)
            return RoleErrors.NotFound;

        if (!RolePolicy.IsPlatformAdmin(actorRole.Name))
        {
            if (actor.TenantId is not { } tenantId)
                return UserErrors.NoTenant;

            if (role.TenantId is null)
            {
                if (!RoleNames.IsSystem(role.Name))
                    return RoleErrors.NotFound;
            }
            else if (role.TenantId != tenantId)
            {
                return RoleErrors.NotFound;
            }
        }

        return RoleMapping.ToResponse(role);
    }
}
