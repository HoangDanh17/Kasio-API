using Kasio.Domain.Roles;
using Kasio.Domain.Tenants;
using Xunit;

namespace Kasio.UnitTests;

public sealed class RoleTenantTests
{
    [Fact]
    public void Custom_role_without_tenant_is_rejected()
    {
        var result = Role.Create("KeToan");

        Assert.True(result.IsError);
        Assert.Equal("Role.TenantRequired", result.FirstError.Code);
    }

    [Fact]
    public void Custom_role_with_tenant_is_created_and_owned_by_that_tenant()
    {
        var tenantId = TenantId.New();

        var result = Role.Create("KeToan", tenantId);

        Assert.False(result.IsError);
        Assert.Equal(tenantId, result.Value.TenantId);
    }

    [Fact]
    public void System_role_is_global()
    {
        var result = Role.CreateSystem(RoleNames.Owner);

        Assert.False(result.IsError);
        Assert.Null(result.Value.TenantId);
    }

    [Fact]
    public void Tenant_role_cannot_use_a_system_role_name()
    {
        var result = Role.Create(RoleNames.Owner, TenantId.New());

        Assert.True(result.IsError);
        Assert.Equal("Role.SystemRole", result.FirstError.Code);
    }

    [Fact]
    public void Custom_role_cannot_be_renamed_to_a_system_role_name()
    {
        var role = Role.Create("KeToan", TenantId.New()).Value;

        var result = role.Update(RoleNames.Admin);

        Assert.True(result.IsError);
        Assert.Equal("Role.SystemRole", result.FirstError.Code);
    }
}
