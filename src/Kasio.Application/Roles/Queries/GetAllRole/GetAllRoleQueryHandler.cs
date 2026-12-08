using ErrorOr;
using Kasio.Application.Roles;
using Kasio.Contracts.Role;
using Kasio.Domain.Repositories;
using Kasio.Domain.Roles;
using Kasio.Domain.Users;
using MediatR;

namespace Kasio.Application.Roles.Queries.GetAllRole;

public sealed class GetAllRoleQueryHandler(
    IRoleRepository roleRepository,
    IUserRepository userRepository)
    : IRequestHandler<GetAllRoleQuery, ErrorOr<IReadOnlyList<RoleResponse>>>
{
    public async Task<ErrorOr<IReadOnlyList<RoleResponse>>> Handle(
        GetAllRoleQuery request, CancellationToken cancellationToken)
    {
        var actor = await userRepository.GetByIdAsync(new UserId(request.ActorUserId), cancellationToken);

        if (actor is null)
            return UserErrors.ActorNotFound;

        if (!actor.IsActive)
            return UserErrors.AccountDisabled;

        var actorRole = await roleRepository.GetByIdAsync(actor.RoleId, cancellationToken);

        if (actorRole is null)
            return RoleErrors.NotFound;

        IReadOnlyList<Role> roles;

        if (RolePolicy.IsPlatformAdmin(actorRole.Name))
        {
            roles = await roleRepository.GetAllAsync(cancellationToken);
        }
        else
        {
            if (actor.TenantId is not { } tenantId)
                return UserErrors.NoTenant;

            roles = await roleRepository.GetForTenantAsync(tenantId, cancellationToken);
        }

        return roles.Select(RoleMapping.ToResponse).ToList();
    }
}
