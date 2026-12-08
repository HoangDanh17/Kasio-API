using ErrorOr;
using Kasio.Application.Common.Interfaces;
using Kasio.Contracts.User;
using Kasio.Domain.Repositories;
using Kasio.Domain.Roles;
using Kasio.Domain.Tenants;
using Kasio.Domain.Users;
using MediatR;

namespace Kasio.Application.Permissions.Queries.GetUserPermissions;

public sealed class GetUserPermissionsQueryHandler(
    IUserPermissionReader reader,
    IUserRepository userRepository,
    IRoleRepository roleRepository)
    : IRequestHandler<GetUserPermissionsQuery, ErrorOr<IReadOnlyList<UserPermissionStateResponse>>>
{
    public async Task<ErrorOr<IReadOnlyList<UserPermissionStateResponse>>> Handle(
        GetUserPermissionsQuery request, CancellationToken cancellationToken)
    {
        var actor = await userRepository.GetByIdAsync(new UserId(request.ActorUserId), cancellationToken);

        if (actor is null)
            return UserErrors.ActorNotFound;

        if (!actor.IsActive)
            return UserErrors.AccountDisabled;

        var actorRole = await roleRepository.GetByIdAsync(actor.RoleId, cancellationToken);

        if (actorRole is null)
            return RoleErrors.NotFound;

        var target = await userRepository.GetByIdAsync(new UserId(request.UserId), cancellationToken);

        // 404 thay vì 403: không để lộ sự tồn tại của user tenant khác.
        if (target is null)
            return UserErrors.NotFound;

        // Tự xem quyền của chính mình luôn được phép, kể cả tài khoản chưa thuộc tenant.
        var isSelf = actor.Id == target.Id;

        if (!isSelf
            && !TenantAccessPolicy.CanAccess(
                actor.TenantId,
                RolePolicy.IsPlatformAdmin(actorRole.Name),
                target.TenantId))
            return UserErrors.NotFound;

        var states = await reader.GetStatesAsync(target.Id, cancellationToken);

        if (states is null)
            return UserErrors.NotFound;

        return states.ToList();
    }
}
