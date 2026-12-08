namespace Kasio.Contracts.Room;

public sealed record UpdateRoomRequest(
    string Code,
    decimal Area,
    long Rent,
    long Deposit,
    string Status,
    IReadOnlyList<RoomAmenityRequest>? Amenities = null,
    IReadOnlyList<string>? Images = null);
