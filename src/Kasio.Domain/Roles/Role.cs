using ErrorOr;
using Kasio.Domain.Common;
using Kasio.Domain.Permissions;
using Kasio.Domain.Roles.Events;
using Kasio.Domain.Tenants;

namespace Kasio.Domain.Roles;

public sealed class Role : AggregateRoot<RoleId>
{
    public string Name { get; private set; } = null!;

    /// <summary>Null với role hệ thống; có giá trị với role tùy chỉnh của một tenant.</summary>
    public TenantId? TenantId { get; private set; }

    private readonly List<Permission> _permissions = [];
    public IReadOnlyCollection<Permission> Permissions => _permissions.AsReadOnly();

    private Role() { }
    private Role(RoleId id, string name, TenantId? tenantId)
    {
        Id = id;
        Name = name;
        TenantId = tenantId;
    }

    /// <summary>Tạo role hệ thống toàn cục. Chỉ dùng cho các tên trong <see cref="RoleNames"/>.</summary>
    public static ErrorOr<Role> Create(string name) => CreateCore(name, tenantId: null);

    /// <summary>Tạo role tùy chỉnh thuộc một tenant.</summary>
    public static ErrorOr<Role> Create(string name, TenantId tenantId) => CreateCore(name, tenantId);

    public static ErrorOr<Role> CreateSystem(string name) => CreateCore(name, tenantId: null);

    private static ErrorOr<Role> CreateCore(string name, TenantId? tenantId)
    {
        if (string.IsNullOrWhiteSpace(name))
            return RoleErrors.InvalidName;

        var normalizedName = name.Trim();
        var isSystemName = RoleNames.IsSystem(normalizedName);

        // Role hệ thống phải toàn cục; role tùy chỉnh bắt buộc thuộc một tenant.
        if (isSystemName && tenantId is not null)
            return RoleErrors.SystemRole;

        if (!isSystemName && tenantId is null)
            return RoleErrors.TenantRequired;

        var role = new Role(RoleId.New(), normalizedName, tenantId);

        role.RaiseDomainEvent(new RoleCreatedDomainEvent(role.Id, normalizedName, DateTime.UtcNow));
        return role;
    }

    public ErrorOr<Success> Update(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            return RoleErrors.InvalidName;

        var normalizedName = name.Trim();

        // Không cho role tùy chỉnh đổi tên thành role hệ thống.
        if (RoleNames.IsSystem(normalizedName))
            return RoleErrors.SystemRole;

        Name = normalizedName;

        RaiseDomainEvent(new RoleUpdatedDomainEvent(Id, Name, DateTime.UtcNow));

        return Result.Success;
    }

    public void Delete() => RaiseDomainEvent(new RoleDeletedDomainEvent(Id, DateTime.UtcNow));

    public ErrorOr<Success> AddPermission(Permission permission)
    {
        if (_permissions.Exists(p => p.Id == permission.Id))
            return RoleErrors.PermissionAlreadyGranted;

        _permissions.Add(permission);

        RaiseDomainEvent(new RolePermissionGrantedDomainEvent(Id, permission.Id, DateTime.UtcNow));

        return Result.Success;
    }

    public ErrorOr<Success> RemovePermission(Permission permission)
    {
        var existingPermission = _permissions.FirstOrDefault(p => p.Id == permission.Id);

        if (existingPermission is null)
            return RoleErrors.PermissionNotGranted;

        _permissions.Remove(existingPermission);

        RaiseDomainEvent(new RolePermissionRemovedDomainEvent(Id, permission.Id, DateTime.UtcNow));

        return Result.Success;
    }
}
