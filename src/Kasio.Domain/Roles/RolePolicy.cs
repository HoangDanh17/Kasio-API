namespace Kasio.Domain.Roles;

/// <summary>
/// Ai được tạo tài khoản với role nào và ai được quản lý tài khoản.
/// Admin chỉ tạo Owner; staff tenant do Owner quản lý (BR-48).
/// </summary>
public static class RolePolicy
{
    /// <summary>Platform Admin không thuộc tenant và được phép thao tác xuyên tenant.</summary>
    public static bool IsPlatformAdmin(string roleName) =>
        string.Equals(roleName, RoleNames.Admin, StringComparison.Ordinal);

    /// <summary>Tạo tài khoản: Admin chỉ tạo Owner; Owner chỉ tạo được role dưới mình.</summary>
    public static bool CanCreateAccount(string actorRole, string targetRole)
    {
        if (string.Equals(targetRole, RoleNames.Admin, StringComparison.Ordinal))
            return false;

        if (string.Equals(actorRole, RoleNames.Admin, StringComparison.Ordinal))
            return string.Equals(targetRole, RoleNames.Owner, StringComparison.Ordinal);

        return string.Equals(actorRole, RoleNames.Owner, StringComparison.Ordinal)
            && !string.Equals(targetRole, RoleNames.Owner, StringComparison.Ordinal);
    }

    /// <summary>
    /// Quản lý tài khoản: không ai quản được Admin; chỉ Owner quản được role dưới mình.
    /// Admin không có staff.manage nên không quản lý staff tenant qua API tenant.
    /// </summary>
    public static bool CanManageAccount(string actorRole, string targetRole)
    {
        if (string.Equals(targetRole, RoleNames.Admin, StringComparison.Ordinal))
            return false;

        return string.Equals(actorRole, RoleNames.Owner, StringComparison.Ordinal)
            && !string.Equals(targetRole, RoleNames.Owner, StringComparison.Ordinal);
    }
}
