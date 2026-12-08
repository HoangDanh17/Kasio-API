using Kasio.Application.Rooms.Commands.UpdateRoom;
using Kasio.Application.Rooms.Queries.GetRoomById;
using Kasio.Contracts.Room;
using Kasio.Domain.Permissions;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Kasio.Api.Controllers;

[Route("api/rooms")]
public sealed class RoomsController(ISender mediator) : ApiController
{
    [HttpGet("{id:guid}")]
    [Authorize(Policy = PermissionCatalog.RoomRead)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
    {
        if (CurrentUserId is not { } actorId)
            return Unauthorized();

        var result = await mediator.Send(new GetRoomByIdQuery(id, actorId), ct);

        return result.Match(value => Ok(value), errors => Problem(errors));
    }

    [HttpPut("{id:guid}")]
    [Authorize(Policy = PermissionCatalog.RoomWrite)]
    public async Task<IActionResult> Update(Guid id, UpdateRoomRequest request, CancellationToken ct)
    {
        if (CurrentUserId is not { } actorId)
            return Unauthorized();

        var command = new UpdateRoomCommand(
            id,
            request.Code,
            request.Area,
            request.Rent,
            request.Deposit,
            request.Status,
            request.Amenities,
            request.Images,
            actorId);

        var result = await mediator.Send(command, ct);

        return result.Match(value => Ok(value), errors => Problem(errors));
    }
}
