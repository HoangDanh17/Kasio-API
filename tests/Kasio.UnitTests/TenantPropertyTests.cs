using Kasio.Domain.Properties;
using Kasio.Domain.Tenants;
using Kasio.Domain.Tenants.Events;
using Kasio.Domain.Users;
using Xunit;

namespace Kasio.UnitTests;

public sealed class TenantPropertyTests
{
    [Fact]
    public void Create_rejects_blank_name()
    {
        var result = Tenant.Create("  ");

        Assert.True(result.IsError);
        Assert.Equal("Tenant.InvalidName", result.FirstError.Code);
    }

    [Fact]
    public void AttachOwner_sets_owner_and_raises_event()
    {
        var tenant = Tenant.Create("Nha tro Hoa Binh").Value;
        var ownerId = UserId.New();

        var result = tenant.AttachOwner(ownerId);

        Assert.False(result.IsError);
        Assert.Equal(ownerId, tenant.OwnerUserId);
        Assert.IsType<TenantOwnerAssignedDomainEvent>(tenant.DomainEvents.Last());
    }

    [Fact]
    public void AttachOwner_second_different_owner_is_conflict()
    {
        var tenant = Tenant.Create("Nha tro Hoa Binh").Value;
        tenant.AttachOwner(UserId.New());

        var result = tenant.AttachOwner(UserId.New());

        Assert.True(result.IsError);
        Assert.Equal("Tenant.AlreadyHasOwner", result.FirstError.Code);
    }

    [Fact]
    public void Property_requires_tenant()
    {
        var result = Property.Create(
            new TenantId(Guid.Empty), "Tro 1", "12 Le Loi", "TP.HCM", "Phuong 1");

        Assert.True(result.IsError);
        Assert.Equal("Property.InvalidTenant", result.FirstError.Code);
    }

    [Fact]
    public void Property_requires_province_and_ward()
    {
        var missingProvince = Property.Create(
            TenantId.New(), "Tro 1", "12 Le Loi", "", "Phuong 1");
        var missingWard = Property.Create(
            TenantId.New(), "Tro 1", "12 Le Loi", "TP.HCM", " ");

        Assert.Equal("Property.InvalidProvince", missingProvince.FirstError.Code);
        Assert.Equal("Property.InvalidWard", missingWard.FirstError.Code);
    }

    [Fact]
    public void Property_carries_new_fields_and_can_be_archived()
    {
        var property = Property.Create(
            TenantId.New(),
            "Tro 1",
            "12 Le Loi",
            "TP.HCM",
            "Phuong 1",
            ["Wifi", "Parking"],
            "No smoking",
            "Near market").Value;

        Assert.Equal(["Wifi", "Parking"], property.Amenities);
        Assert.Equal("TP.HCM", property.Province);
        Assert.Equal("Phuong 1", property.Ward);

        var archived = property.Archive();

        Assert.False(archived.IsError);
        Assert.Equal(PropertyStatus.Archived, property.Status);
        Assert.NotNull(property.ArchivedAt);
    }

    [Fact]
    public void Tenant_suspend_requires_reason_and_can_reactivate()
    {
        var tenant = Tenant.Create("Nha tro Hoa Binh").Value;

        var missingReason = tenant.Suspend(" ");
        Assert.Equal("Tenant.StatusReasonRequired", missingReason.FirstError.Code);

        var suspended = tenant.Suspend("Vi pham");
        Assert.False(suspended.IsError);
        Assert.Equal(TenantStatus.Suspended, tenant.Status);
        Assert.Equal("Vi pham", tenant.StatusReason);

        var activated = tenant.Activate();
        Assert.False(activated.IsError);
        Assert.Equal(TenantStatus.Active, tenant.Status);
        Assert.Null(tenant.StatusReason);
    }
}
