using ErrorOr;
using Kasio.Application.Common.Interfaces;
using Kasio.Contracts.User;
using Kasio.Domain.Repositories;
using Kasio.Domain.Roles;
using Kasio.Domain.Users;
using MediatR;

namespace Kasio.Application.Permissions.Queries.GetPlatformUserPermissions;

public sealed class GetPlatformUserPermissionsQueryHandler(
    IUserRepository userRepository,
    IRoleRepository roleRepository,
    IUserPermissionReader reader)
    : IRequestHandler<GetPlatformUserPermissionsQuery, ErrorOr<IReadOnlyList<UserPermissionStateResponse>>>
{
    public async Task<ErrorOr<IReadOnlyList<UserPermissionStateResponse>>> Handle(
        GetPlatformUserPermissionsQuery request, CancellationToken cancellationToken)
    {
        var user = await userRepository.GetByIdAsync(new UserId(request.UserId), cancellationToken);

        if (user is null)
            return UserErrors.NotFound;

        var role = await roleRepository.GetByIdAsync(user.RoleId, cancellationToken);

        if (role is null)
            return RoleErrors.NotFound;

        if (!RolePolicy.IsPlatformAdmin(role.Name))
            return UserErrors.NotPlatformAdmin;

        var states = await reader.GetStatesAsync(user.Id, cancellationToken);

        if (states is null)
            return UserErrors.NotFound;

        return states.ToList();
    }
}
