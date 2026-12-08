using ErrorOr;
using Kasio.Domain.Repositories;
using Kasio.Domain.Roles;
using Kasio.Domain.Tenants;
using Kasio.Domain.Users;
using MediatR;

namespace Kasio.Application.Users.Commands.ReactivateUser;

public sealed class ReactivateUserCommandHandler(
    IUserRepository userRepository,
    IRoleRepository roleRepository) : IRequestHandler<ReactivateUserCommand, ErrorOr<Success>>
{
    public async Task<ErrorOr<Success>> Handle(
        ReactivateUserCommand request, CancellationToken cancellationToken)
    {
        var actor = await userRepository.GetByIdAsync(
            new UserId(request.ActorUserId), cancellationToken);

        if (actor is null)
            return UserErrors.ActorNotFound;

        if (!actor.IsActive)
            return UserErrors.AccountDisabled;

        var user = await userRepository.GetByIdAsync(new UserId(request.UserId), cancellationToken);

        if (user is null)
            return UserErrors.NotFound;

        var actorRole = await roleRepository.GetByIdAsync(actor.RoleId, cancellationToken);

        if (actorRole is null)
            return RoleErrors.NotFound;

        if (!TenantAccessPolicy.CanAccess(
                actor.TenantId, RolePolicy.IsPlatformAdmin(actorRole.Name), user.TenantId))
            return UserErrors.NotFound;

        var targetRole = await roleRepository.GetByIdAsync(user.RoleId, cancellationToken);

        if (targetRole is null)
            return RoleErrors.NotFound;

        if (string.Equals(targetRole.Name, RoleNames.Owner, StringComparison.Ordinal))
            return UserErrors.CannotManageOwnerAccount;

        if (string.Equals(targetRole.Name, RoleNames.Admin, StringComparison.Ordinal))
            return UserErrors.CannotManageAdminAccount;

        if (!RolePolicy.CanManageAccount(actorRole.Name, targetRole.Name))
            return UserErrors.CannotManageAccount;

        user.Reactivate();

        return Result.Success;
    }
}
