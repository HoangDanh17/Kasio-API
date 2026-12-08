using Kasio.Contracts.Role;
using Kasio.Domain.Permissions;
using Kasio.Domain.Roles;
using Kasio.Domain.Tenants;
using Riok.Mapperly.Abstractions;

namespace Kasio.Application.Roles;

[Mapper(RequiredMappingStrategy = RequiredMappingStrategy.Target)]
internal static partial class RoleMapping
{
    public static partial RoleResponse ToResponse(Role role);

    public static PermissionResponse ToResponse(Permission permission) =>
        new(
            permission.Id.Value,
            permission.Name,
            permission.Group,
            permission.IsSensitive,
            PermissionCatalog.IsOwnerReserved(permission.Name));

    private static Guid MapRoleId(RoleId id) => id.Value;

    private static Guid? MapTenantId(TenantId? tenantId) => tenantId?.Value;

    private static Guid MapPermissionId(PermissionId id) => id.Value;

}
