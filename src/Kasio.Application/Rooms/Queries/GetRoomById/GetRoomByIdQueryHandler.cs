using ErrorOr;
using Kasio.Application.Rooms;
using Kasio.Contracts.Room;
using Kasio.Domain.Repositories;
using Kasio.Domain.Roles;
using Kasio.Domain.Rooms;
using Kasio.Domain.Users;
using MediatR;

namespace Kasio.Application.Rooms.Queries.GetRoomById;

public sealed class GetRoomByIdQueryHandler(
    IUserRepository userRepository,
    IRoleRepository roleRepository,
    IRoomRepository roomRepository)
    : IRequestHandler<GetRoomByIdQuery, ErrorOr<RoomResponse>>
{
    public async Task<ErrorOr<RoomResponse>> Handle(
        GetRoomByIdQuery request, CancellationToken cancellationToken)
    {
        var actor = await userRepository.GetByIdAsync(new UserId(request.ActorUserId), cancellationToken);

        if (actor is null)
            return UserErrors.ActorNotFound;

        if (!actor.IsActive)
            return UserErrors.AccountDisabled;

        if (actor.TenantId is not { } tenantId)
            return UserErrors.NoTenant;

        var actorRole = await roleRepository.GetByIdAsync(actor.RoleId, cancellationToken);

        if (actorRole is null)
            return RoleErrors.NotFound;

        var room = await roomRepository.GetByIdForTenantAsync(
            new RoomId(request.RoomId), tenantId, cancellationToken);

        if (room is null)
            return RoomErrors.NotFound;

        return RoomMapping.ToResponse(room);
    }
}
