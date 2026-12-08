namespace Kasio.Domain.Tenants;

/// <summary>
/// Ranh giới tenant: chỉ Platform Admin đi xuyên tenant; user khác chỉ chạm dữ liệu
/// của đúng tenant mình. User chưa được gắn tenant thì không thấy dữ liệu tenant nào.
/// </summary>
public static class TenantAccessPolicy
{
    public static bool CanAccess(TenantId? actorTenantId, bool actorIsPlatformAdmin, TenantId? targetTenantId)
        => actorIsPlatformAdmin || (actorTenantId is not null && actorTenantId == targetTenantId);
}
