using Kasio.Application.Common.Messaging;
using Kasio.Contracts.Common;
using Kasio.Contracts.Room;

namespace Kasio.Application.Rooms.Queries.GetRooms;

public sealed record GetRoomsQuery(
    Guid PropertyId,
    Guid ActorUserId,
    string? Search,
    string? Status,
    int Page,
    int PageSize) : IQuery<PagedResponse<RoomResponse>>;
