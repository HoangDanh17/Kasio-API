using ErrorOr;
using Kasio.Application.Users;
using Kasio.Contracts.User;
using Kasio.Domain.Repositories;
using Kasio.Domain.Roles;
using Kasio.Domain.Tenants;
using Kasio.Domain.Users;
using MediatR;

namespace Kasio.Application.Users.Queries.GetUserById;

public sealed class GetUserByIdQueryHandler(
    IUserRepository userRepository,
    IRoleRepository roleRepository
    ) : IRequestHandler<GetUserByIdQuery, ErrorOr<UserResponse>>
{
    public async Task<ErrorOr<UserResponse>> Handle(GetUserByIdQuery request, CancellationToken cancellationToken)
    {
        var actor = await userRepository.GetByIdAsync(new UserId(request.ActorUserId), cancellationToken);

        if (actor is null)
            return UserErrors.ActorNotFound;

        if (!actor.IsActive)
            return UserErrors.AccountDisabled;

        var actorRole = await roleRepository.GetByIdAsync(actor.RoleId, cancellationToken);

        if (actorRole is null)
            return RoleErrors.NotFound;

        var user = await userRepository.GetByIdAsync(new UserId(request.Id), cancellationToken);

        // 404 thay vì 403: không để lộ sự tồn tại của user tenant khác.
        if (user is null)
            return UserErrors.NotFound;

        if (!TenantAccessPolicy.CanAccess(actor.TenantId, RolePolicy.IsPlatformAdmin(actorRole.Name), user.TenantId))
            return UserErrors.NotFound;

        var role = await roleRepository.GetByIdAsync(user.RoleId, cancellationToken);

        return UserMapping.ToResponse(user, role?.Name ?? string.Empty);
    }
}
