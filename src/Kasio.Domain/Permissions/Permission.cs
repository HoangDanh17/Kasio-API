using Kasio.Domain.Common;

namespace Kasio.Domain.Permissions;

public sealed class Permission : Entity<PermissionId>
{
    public string Name { get; private set; } = null!;
    public string Group { get; private set; } = null!;
    public bool IsSensitive { get; private set; }

    private Permission() { }

    public Permission(PermissionId id, string name, string group, bool isSensitive)
    {
        if (id.Value == Guid.Empty)
            throw new ArgumentException("Permission ID không được rỗng.", nameof(id));

        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Permission name không được rỗng.", nameof(name));

        if (string.IsNullOrWhiteSpace(group))
            throw new ArgumentException("Permission group không được rỗng.", nameof(group));

        Id = id;
        Name = name.Trim();
        Group = group.Trim();
        IsSensitive = isSensitive;
    }
}
