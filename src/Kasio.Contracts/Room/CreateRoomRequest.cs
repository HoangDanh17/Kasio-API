namespace Kasio.Contracts.Room;

public sealed record CreateRoomRequest(
    string Code,
    decimal Area,
    long Rent,
    long Deposit,
    IReadOnlyList<RoomAmenityRequest>? Amenities = null,
    IReadOnlyList<string>? Images = null);
