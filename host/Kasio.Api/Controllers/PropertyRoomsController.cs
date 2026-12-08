using Kasio.Application.Rooms.Commands.CreateRoom;
using Kasio.Application.Rooms.Queries.GetRooms;
using Kasio.Contracts.Room;
using Kasio.Domain.Permissions;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Kasio.Api.Controllers;

[Route("api/properties/{propertyId:guid}/rooms")]
public sealed class PropertyRoomsController(ISender mediator) : ApiController
{
    [HttpPost]
    [Authorize(Policy = PermissionCatalog.RoomWrite)]
    public async Task<IActionResult> Create(
        Guid propertyId, CreateRoomRequest request, CancellationToken ct)
    {
        if (CurrentUserId is not { } actorId)
            return Unauthorized();

        var command = new CreateRoomCommand(
            propertyId,
            request.Code,
            request.Area,
            request.Rent,
            request.Deposit,
            request.Amenities,
            request.Images,
            actorId);

        var result = await mediator.Send(command, ct);

        return result.Match(
            value => StatusCode(StatusCodes.Status201Created, value),
            errors => Problem(errors));
    }

    [HttpGet]
    [Authorize(Policy = PermissionCatalog.RoomRead)]
    public async Task<IActionResult> GetAll(
        Guid propertyId,
        [FromQuery] string? search,
        [FromQuery] string? status,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken ct = default)
    {
        if (CurrentUserId is not { } actorId)
            return Unauthorized();

        var result = await mediator.Send(
            new GetRoomsQuery(propertyId, actorId, search, status, page, pageSize), ct);

        return result.Match(value => Ok(value), errors => Problem(errors));
    }
}
