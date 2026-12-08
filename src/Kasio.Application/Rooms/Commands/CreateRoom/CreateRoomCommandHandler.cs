using ErrorOr;
using Kasio.Application.Rooms;
using Kasio.Contracts.Room;
using Kasio.Domain.Properties;
using Kasio.Domain.Repositories;
using Kasio.Domain.Roles;
using Kasio.Domain.Rooms;
using Kasio.Domain.Tenants;
using Kasio.Domain.Users;
using MediatR;

namespace Kasio.Application.Rooms.Commands.CreateRoom;

public sealed class CreateRoomCommandHandler(
    IUserRepository userRepository,
    IRoleRepository roleRepository,
    IPropertyRepository propertyRepository,
    IRoomRepository roomRepository)
    : IRequestHandler<CreateRoomCommand, ErrorOr<RoomResponse>>
{
    public async Task<ErrorOr<RoomResponse>> Handle(
        CreateRoomCommand request, CancellationToken cancellationToken)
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

        var property = await propertyRepository.GetByIdForTenantAsync(
            new PropertyId(request.PropertyId), tenantId, cancellationToken);

        if (property is null)
            return PropertyErrors.NotFound;

        if (await roomRepository.CodeExistsAsync(
                tenantId, property.Id, request.Code, cancellationToken))
            return RoomErrors.CodeExists;

        var roomResult = Room.Create(
            tenantId,
            property.Id,
            request.Code,
            request.Area,
            request.Rent,
            request.Deposit,
            request.Amenities?.Select(a => new RoomAmenity(a.Name, a.Quantity)),
            request.Images);

        if (roomResult.IsError)
            return roomResult.Errors;

        await roomRepository.AddAsync(roomResult.Value, cancellationToken);

        return RoomMapping.ToResponse(roomResult.Value);
    }
}
