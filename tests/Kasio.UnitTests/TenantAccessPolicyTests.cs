using Kasio.Domain.Tenants;
using Xunit;

namespace Kasio.UnitTests;

public sealed class TenantAccessPolicyTests
{
    [Fact]
    public void Platform_admin_can_access_any_tenant()
    {
        var target = TenantId.New();

        Assert.True(TenantAccessPolicy.CanAccess(null, actorIsPlatformAdmin: true, target));
        Assert.True(TenantAccessPolicy.CanAccess(TenantId.New(), actorIsPlatformAdmin: true, target));
    }

    [Fact]
    public void Same_tenant_is_allowed()
    {
        var tenantId = TenantId.New();

        Assert.True(TenantAccessPolicy.CanAccess(tenantId, actorIsPlatformAdmin: false, tenantId));
    }

    [Fact]
    public void Other_tenant_is_denied()
    {
        Assert.False(TenantAccessPolicy.CanAccess(TenantId.New(), actorIsPlatformAdmin: false, TenantId.New()));
    }

    [Fact]
    public void User_without_tenant_cannot_access_tenant_data()
    {
        Assert.False(TenantAccessPolicy.CanAccess(null, actorIsPlatformAdmin: false, TenantId.New()));
        Assert.False(TenantAccessPolicy.CanAccess(null, actorIsPlatformAdmin: false, null));
    }
}
