using Kasio.Application.Common.Messaging;
using Kasio.Contracts.Room;

namespace Kasio.Application.Rooms.Queries.GetRoomById;

public sealed record GetRoomByIdQuery(Guid RoomId, Guid ActorUserId) : IQuery<RoomResponse>;
