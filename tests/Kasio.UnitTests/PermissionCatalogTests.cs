using Kasio.Domain.Permissions;
using Xunit;

namespace Kasio.UnitTests;

public sealed class PermissionCatalogTests
{
    [Fact]
    public void Codes_are_unique()
    {
        var codes = PermissionCatalog.Codes.ToList();

        Assert.Equal(codes.Count, codes.Distinct(StringComparer.Ordinal).Count());
    }

    [Fact]
    public void OwnerOnly_codes_exist_in_catalog()
    {
        var codes = PermissionCatalog.Codes.ToHashSet(StringComparer.Ordinal);

        Assert.All(PermissionCatalog.OwnerOnly, code => Assert.Contains(code, codes));
    }

    [Fact]
    public void IdOf_is_deterministic_and_depends_on_code()
    {
        Assert.Equal(PermissionCatalog.IdOf("user.read"), PermissionCatalog.IdOf("user.read"));
        Assert.NotEqual(PermissionCatalog.IdOf("user.read"), PermissionCatalog.IdOf("user.write"));
    }
}
