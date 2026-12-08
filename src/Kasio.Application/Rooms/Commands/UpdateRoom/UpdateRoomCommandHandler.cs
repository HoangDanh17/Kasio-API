using ErrorOr;
using Kasio.Application.Rooms;
using Kasio.Contracts.Room;
using Kasio.Domain.Repositories;
using Kasio.Domain.Roles;
using Kasio.Domain.Rooms;
using Kasio.Domain.Users;
using MediatR;

namespace Kasio.Application.Rooms.Commands.UpdateRoom;

public sealed class UpdateRoomCommandHandler(
    IUserRepository userRepository,
    IRoleRepository roleRepository,
    IRoomRepository roomRepository,
    ILeaseRepository leaseRepository)
    : IRequestHandler<UpdateRoomCommand, ErrorOr<RoomResponse>>
{
    public async Task<ErrorOr<RoomResponse>> Handle(
        UpdateRoomCommand request, CancellationToken cancellationToken)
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

        var normalizedCode = request.Code.Trim();

        if (!string.Equals(room.Code, normalizedCode, StringComparison.Ordinal)
            && await roomRepository.CodeExistsAsync(
                tenantId, room.PropertyId, normalizedCode, cancellationToken))
            return RoomErrors.CodeExists;

        if (!Enum.TryParse<RoomStatus>(request.Status, ignoreCase: true, out var status)
            || !Enum.IsDefined(status))
            return RoomErrors.InvalidStatus;

        var hasActiveLease = await leaseRepository.HasActiveForRoomAsync(room.Id, cancellationToken);

        if (hasActiveLease
            && (!string.Equals(room.Code, normalizedCode, StringComparison.Ordinal)
                || room.Area != request.Area
                || room.Rent != request.Rent
                || room.Deposit != request.Deposit
                || room.Status != status))
            return RoomErrors.LockedByActiveLease;

        var updated = room.Update(
            normalizedCode,
            request.Area,
            request.Rent,
            request.Deposit,
            request.Amenities?.Select(a => new RoomAmenity(a.Name, a.Quantity)),
            status,
            request.Images);

        if (updated.IsError)
            return updated.Errors;

        return RoomMapping.ToResponse(room);
    }
}
