using ErrorOr;
using Kasio.Domain.Permissions;
using Kasio.Domain.Repositories;
using Kasio.Domain.Roles;
using Kasio.Domain.Users;
using MediatR;

namespace Kasio.Application.Permissions.Commands.UpdatePlatformUserPermissions;

/// <summary>
/// Platform Admin chỉnh override quyền cho tài khoản Platform Admin khác (hoặc chính mình).
/// Không áp PermissionGrantPolicy vì đây là phạm vi platform, không phải tenant.
/// </summary>
public sealed class UpdatePlatformUserPermissionsCommandHandler(
    IUserRepository userRepository,
    IRoleRepository roleRepository,
    IPermissionRepository permissionRepository)
    : IRequestHandler<UpdatePlatformUserPermissionsCommand, ErrorOr<Success>>
{
    public async Task<ErrorOr<Success>> Handle(
        UpdatePlatformUserPermissionsCommand request, CancellationToken cancellationToken)
    {
        var actor = await LoadPlatformAdminAsync(request.ActorUserId, cancellationToken);

        if (actor.IsError)
            return actor.Errors;

        var target = await LoadPlatformAdminAsync(request.UserId, cancellationToken);

        if (target.IsError)
            return target.Errors;

        var ids = request.Changes.Select(change => new PermissionId(change.PermissionId)).Distinct().ToList();
        var found = await permissionRepository.GetByIdsAsync(ids, cancellationToken);

        if (found.Count != ids.Count)
            return PermissionErrors.NotFound;

        var nameById = found.ToDictionary(permission => permission.Id, permission => permission.Name);

        foreach (var change in request.Changes)
        {
            var permissionId = new PermissionId(change.PermissionId);
            var effect = Enum.Parse<PermissionEffect>(change.Effect, ignoreCase: true);

            var isSelfLockout = target.Value.Id == actor.Value.Id
                && string.Equals(
                    nameById[permissionId], PermissionCatalog.PlatformPermissionManage, StringComparison.Ordinal)
                && effect == PermissionEffect.Deny;

            if (isSelfLockout)
                return UserErrors.CannotRemoveOwnPlatformPermission;

            target.Value.SetPermission(permissionId, effect);
        }

        return Result.Success;
    }

    private async Task<ErrorOr<User>> LoadPlatformAdminAsync(Guid userId, CancellationToken cancellationToken)
    {
        var user = await userRepository.GetByIdAsync(new UserId(userId), cancellationToken);

        if (user is null)
            return UserErrors.NotFound;

        if (!user.IsActive)
            return UserErrors.AccountDisabled;

        var role = await roleRepository.GetByIdAsync(user.RoleId, cancellationToken);

        if (role is null)
            return RoleErrors.NotFound;

        return RolePolicy.IsPlatformAdmin(role.Name) ? user : UserErrors.NotPlatformAdmin;
    }
}
