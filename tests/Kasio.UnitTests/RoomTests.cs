using Kasio.Domain.Properties;
using Kasio.Domain.Rooms;
using Kasio.Domain.Tenants;
using Xunit;

namespace Kasio.UnitTests;

public sealed class RoomTests
{
    [Fact]
    public void Create_sets_vacant_status_and_version_one()
    {
        var room = CreateRoom();

        Assert.Equal(RoomStatus.Vacant, room.Status);
        Assert.Equal(1, room.Version);
        Assert.Equal([new RoomAmenity("Wifi", 2)], room.Amenities);
    }

    [Fact]
    public void Create_rejects_invalid_fields()
    {
        Assert.Equal("Room.InvalidTenant", Room.Create(
            new TenantId(Guid.Empty), PropertyId.New(), "P1", 20, 1, 1).FirstError.Code);
        Assert.Equal("Room.InvalidProperty", Room.Create(
            TenantId.New(), new PropertyId(Guid.Empty), "P1", 20, 1, 1).FirstError.Code);
        Assert.Equal("Room.InvalidCode", Room.Create(
            TenantId.New(), PropertyId.New(), " ", 20, 1, 1).FirstError.Code);
        Assert.Equal("Room.InvalidArea", Room.Create(
            TenantId.New(), PropertyId.New(), "P1", 0, 1, 1).FirstError.Code);
        Assert.Equal("Room.InvalidRent", Room.Create(
            TenantId.New(), PropertyId.New(), "P1", 20, -1, 1).FirstError.Code);
        Assert.Equal("Room.InvalidDeposit", Room.Create(
            TenantId.New(), PropertyId.New(), "P1", 20, 1, -1).FirstError.Code);
    }

    [Fact]
    public void Status_follows_documented_transitions()
    {
        var room = CreateRoom();

        Assert.False(room.ChangeStatus(RoomStatus.Reserved).IsError);
        Assert.False(room.ChangeStatus(RoomStatus.Occupied).IsError);
        Assert.False(room.ChangeStatus(RoomStatus.Ending).IsError);
        Assert.False(room.ChangeStatus(RoomStatus.Vacant).IsError);

        Assert.Equal(RoomStatus.Vacant, room.Status);
        Assert.Equal(5, room.Version);
    }

    [Fact]
    public void Vacant_can_go_directly_to_occupied_for_lease_activation()
    {
        var room = CreateRoom();

        Assert.False(room.ChangeStatus(RoomStatus.Occupied).IsError);

        Assert.Equal(RoomStatus.Occupied, room.Status);
        Assert.Equal(2, room.Version);
    }

    [Fact]
    public void Invalid_status_transition_is_rejected()
    {
        var room = CreateRoom();

        var result = room.ChangeStatus(RoomStatus.Ending);

        Assert.True(result.IsError);
        Assert.Equal("Room.InvalidStatusTransition", result.FirstError.Code);
        Assert.Equal(RoomStatus.Vacant, room.Status);
    }

    [Fact]
    public void Update_changes_fields_and_increments_version()
    {
        var room = CreateRoom();

        var result = room.Update("P2", 25.5m, 2_000_000, 1_000_000, [new RoomAmenity("Air conditioner", 1)], RoomStatus.Maintenance);

        Assert.False(result.IsError);
        Assert.Equal("P2", room.Code);
        Assert.Equal(25.5m, room.Area);
        Assert.Equal(RoomStatus.Maintenance, room.Status);
        Assert.Equal(2, room.Version);
    }

    private static Room CreateRoom() =>
        Room.Create(
            TenantId.New(),
            PropertyId.New(),
            "P1",
            20.5m,
            1_500_000,
            1_500_000,
            [new RoomAmenity("Wifi", 1), new RoomAmenity("Wifi", 1)]).Value;
}
