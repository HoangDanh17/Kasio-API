using Kasio.Application.Common.Messaging;
using Kasio.Contracts.Room;

namespace Kasio.Application.Rooms.Commands.UpdateRoom;

public sealed record UpdateRoomCommand(
    Guid RoomId,
    string Code,
    decimal Area,
    long Rent,
    long Deposit,
    string Status,
    IReadOnlyList<RoomAmenityRequest>? Amenities,
    IReadOnlyList<string>? Images,
    Guid ActorUserId) : ICommand<RoomResponse>;
