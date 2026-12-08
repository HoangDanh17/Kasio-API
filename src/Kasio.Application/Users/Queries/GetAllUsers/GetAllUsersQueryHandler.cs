using ErrorOr;
using Kasio.Application.Users;
using Kasio.Contracts.Common;
using Kasio.Contracts.User;
using Kasio.Domain.Repositories;
using Kasio.Domain.Roles;
using Kasio.Domain.Users;
using MediatR;

namespace Kasio.Application.Users.Queries.GetAllUsers;

public sealed class GetAllUsersQueryHandler(
    IUserRepository userRepository,
    IRoleRepository roleRepository
    ) : IRequestHandler<GetAllUsersQuery, ErrorOr<PagedResponse<UserResponse>>>
{
    public async Task<ErrorOr<PagedResponse<UserResponse>>> Handle(
        GetAllUsersQuery request, CancellationToken cancellationToken)
    {
        var page = Math.Max(1, request.Page);
        var pageSize = Math.Clamp(request.PageSize, 1, 100);

        var actor = await userRepository.GetByIdAsync(new UserId(request.ActorUserId), cancellationToken);

        if (actor is null)
            return UserErrors.ActorNotFound;

        if (!actor.IsActive)
            return UserErrors.AccountDisabled;

        var actorRole = await roleRepository.GetByIdAsync(actor.RoleId, cancellationToken);

        if (actorRole is null)
            return RoleErrors.NotFound;

        IReadOnlyList<User> users;
        int totalCount;

        if (RolePolicy.IsPlatformAdmin(actorRole.Name))
        {
            users = await userRepository.GetPageAsync(page, pageSize, request.Search, cancellationToken);
            totalCount = await userRepository.CountAsync(request.Search, cancellationToken);
        }
        else
        {
            if (actor.TenantId is not { } tenantId)
                return UserErrors.NoTenant;

            users = await userRepository.GetPageByTenantAsync(
                tenantId, page, pageSize, request.Search, cancellationToken);
            totalCount = await userRepository.CountByTenantAsync(tenantId, request.Search, cancellationToken);
        }

        var roles = await roleRepository.GetAllAsync(cancellationToken);
        var roleNames = roles.ToDictionary(r => r.Id.Value, r => r.Name);

        var items = users
            .Select(u => UserMapping.ToResponse(u, roleNames.GetValueOrDefault(u.RoleId.Value, string.Empty)))
            .ToList();

        return new PagedResponse<UserResponse>(page, pageSize, totalCount, items);
    }
}
