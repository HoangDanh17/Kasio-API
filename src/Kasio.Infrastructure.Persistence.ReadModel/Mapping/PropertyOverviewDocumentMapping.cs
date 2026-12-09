using Kasio.Application.Common.ReadModels;
using Kasio.Infrastructure.Persistence.ReadModel.Documents;

namespace Kasio.Infrastructure.Persistence.ReadModel.Mapping;

internal static class PropertyOverviewDocumentMapping
{
    public static PropertyOverviewMongoDocument ToDocument(PropertyOverviewReadDocument source) => new()
    {
        Id = source.PropertyId,
        TenantId = source.TenantId,
        TenantName = source.TenantName,
        TenantStatus = source.TenantStatus,
        Owner = ToPerson(source.Owner),
        Representatives = source.Representatives
            .Select(ToPerson)
            .Where(person => person is not null)
            .Select(person => person!)
            .ToArray(),
        Name = source.Name,
        Address = source.Address,
        Province = source.Province,
        Ward = source.Ward,
        Status = source.Status,
        Amenities = source.Amenities.ToArray(),
        Rules = source.Rules,
        Notes = source.Notes,
        Rooms = source.Rooms.Select(ToRoom).ToArray(),
        RoomCount = source.RoomCount,
        OccupiedRoomCount = source.OccupiedRoomCount,
        UpdatedAt = source.UpdatedAt,
    };

    public static PropertyOverviewReadDocument ToReadDocument(
        PropertyOverviewMongoDocument source) => new(
        source.Id,
        source.TenantId,
        source.TenantName,
        source.TenantStatus,
        ToPersonRead(source.Owner),
        source.Representatives
            .Select(ToPersonRead)
            .Where(person => person is not null)
            .Select(person => person!)
            .ToList(),
        source.Name,
        source.Address,
        source.Province,
        source.Ward,
        source.Status,
        source.Amenities.ToList(),
        source.Rules,
        source.Notes,
        source.Rooms.Select(room => new PropertyRoomRead(
            room.RoomId, room.Code, room.Status, room.Rent, room.Deposit, room.Area)).ToList(),
        source.RoomCount,
        source.OccupiedRoomCount,
        source.UpdatedAt);

    private static PropertyPersonMongoDocument? ToPerson(PropertyPersonRead? source) =>
        source is null
            ? null
            : new PropertyPersonMongoDocument
            {
                UserId = source.UserId,
                FullName = source.FullName,
                Email = source.Email,
                PhoneNumber = source.PhoneNumber,
            };

    private static PropertyPersonRead? ToPersonRead(PropertyPersonMongoDocument? source) =>
        source is null
            ? null
            : new PropertyPersonRead(
                source.UserId, source.FullName, source.Email, source.PhoneNumber);

    private static PropertyRoomMongoDocument ToRoom(PropertyRoomRead source) => new()
    {
        RoomId = source.RoomId,
        Code = source.Code,
        Status = source.Status,
        Rent = source.Rent,
        Deposit = source.Deposit,
        Area = source.Area,
    };
}
