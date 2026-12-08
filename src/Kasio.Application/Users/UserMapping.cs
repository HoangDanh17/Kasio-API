using Kasio.Contracts.User;
using Kasio.Domain.Roles;
using Kasio.Domain.Tenants;
using Kasio.Domain.Users;
using Riok.Mapperly.Abstractions;

namespace Kasio.Application.Users;

[Mapper(RequiredMappingStrategy = RequiredMappingStrategy.Target)]
internal static partial class UserMapping
{
    [MapperIgnoreTarget(nameof(UserResponse.RoleName))]
    public static partial UserResponse ToResponse(User user);

    public static UserResponse ToResponse(User user, string roleName)
    {
        var response = ToResponse(user);
        response.RoleName = roleName;
        return response;
    }

    private static Guid MapUserId(UserId id) => id.Value;

    private static Guid MapRoleId(RoleId id) => id.Value;

    private static Guid? MapTenantId(TenantId? tenantId) => tenantId?.Value;
}
