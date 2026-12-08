using ErrorOr;
using Kasio.Application.Rooms;
using Kasio.Contracts.Common;
using Kasio.Contracts.Room;
using Kasio.Domain.Properties;
using Kasio.Domain.Repositories;
using Kasio.Domain.Roles;
using Kasio.Domain.Rooms;
using Kasio.Domain.Users;
using MediatR;

namespace Kasio.Application.Rooms.Queries.GetRooms;

public sealed class GetRoomsQueryHandler(
    IUserRepository userRepository,
    IRoleRepository roleRepository,
    IPropertyRepository propertyRepository,
    IRoomRepository roomRepository)
    : IRequestHandler<GetRoomsQuery, ErrorOr<PagedResponse<RoomResponse>>>
{
    public async Task<ErrorOr<PagedResponse<RoomResponse>>> Handle(
        GetRoomsQuery request, CancellationToken cancellationToken)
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

        var page = Math.Max(1, request.Page);
        var pageSize = Math.Clamp(request.PageSize <= 0 ? 20 : request.PageSize, 1, 100);

        RoomStatus? status = Enum.TryParse<RoomStatus>(request.Status, ignoreCase: true, out var parsed)
            ? parsed
            : null;

        var rooms = await roomRepository.GetPageByPropertyAsync(
            tenantId,
            property.Id,
            request.Search,
            status,
            page,
            pageSize,
            cancellationToken);

        var totalCount = await roomRepository.CountByPropertyAsync(
            tenantId, property.Id, request.Search, status, cancellationToken);

        var items = rooms.Select(RoomMapping.ToResponse).ToList();

        return new PagedResponse<RoomResponse>(page, pageSize, totalCount, items);
    }
}
