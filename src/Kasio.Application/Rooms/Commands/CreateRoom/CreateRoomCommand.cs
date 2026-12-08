using Kasio.Application.Common.Messaging;
using Kasio.Contracts.Room;

namespace Kasio.Application.Rooms.Commands.CreateRoom;

public sealed record CreateRoomCommand(
    Guid PropertyId,
    string Code,
    decimal Area,
    long Rent,
    long Deposit,
    IReadOnlyList<RoomAmenityRequest>? Amenities,
    IReadOnlyList<string>? Images,
    Guid ActorUserId) : ICommand<RoomResponse>;
