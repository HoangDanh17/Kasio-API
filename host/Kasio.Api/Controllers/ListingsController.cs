using Kasio.Application.Listings.Commands.CloseListing;
using Kasio.Application.Listings.Commands.CreateListing;
using Kasio.Application.Listings.Commands.UpdateListing;
using Kasio.Application.Listings.Queries.GetListings;
using Kasio.Contracts.Listing;
using Kasio.Domain.Listings;
using Kasio.Domain.Permissions;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Kasio.Api.Controllers;

[Route("api/listings")]
public sealed class ListingsController(ISender mediator) : ApiController
{
    [HttpPost]
    [Authorize(Policy = PermissionCatalog.ListingWrite)]
    public async Task<IActionResult> Create(
        CreateListingRequest request, CancellationToken ct)
    {
        if (CurrentUserId is not { } actorId)
            return Unauthorized();

        var result = await mediator.Send(
            new CreateListingCommand(
                request.RoomId,
                request.Title,
                request.Description,
                request.Rent,
                request.Deposit,
                request.Area,
                request.AddressHidden,
                request.Amenities,
                request.Photos,
                actorId),
            ct);

        return result.Match(
            value => StatusCode(StatusCodes.Status201Created, value),
            errors => Problem(errors));
    }

    [HttpPut("{id:guid}")]
    [Authorize(Policy = PermissionCatalog.ListingWrite)]
    public async Task<IActionResult> Update(
        Guid id, UpdateListingRequest request, CancellationToken ct)
    {
        if (CurrentUserId is not { } actorId)
            return Unauthorized();

        var result = await mediator.Send(
            new UpdateListingCommand(
                id,
                request.Title,
                request.Description,
                request.Rent,
                request.Deposit,
                request.Area,
                request.AddressHidden,
                request.Amenities,
                request.Photos,
                actorId),
            ct);

        return result.Match(value => Ok(value), errors => Problem(errors));
    }

    [HttpPost("{id:guid}/close")]
    [Authorize(Policy = PermissionCatalog.ListingWrite)]
    public async Task<IActionResult> Close(Guid id, CancellationToken ct)
    {
        if (CurrentUserId is not { } actorId)
            return Unauthorized();

        var result = await mediator.Send(new CloseListingCommand(id, actorId), ct);
        return result.Match(value => Ok(value), errors => Problem(errors));
    }

    [HttpGet]
    [Authorize(Policy = PermissionCatalog.ListingRead)]
    public async Task<IActionResult> GetAll(
        [FromQuery] string? status,
        [FromQuery] string? search,
        [FromQuery] Guid? roomId,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken ct = default)
    {
        if (CurrentUserId is not { } actorId)
            return Unauthorized();

        var result = await mediator.Send(
            new GetListingsQuery(
                actorId, ParseStatus(status), search, roomId, page, pageSize), ct);

        return result.Match(value => Ok(value), errors => Problem(errors));
    }

    private static ListingStatus? ParseStatus(string? value) =>
        Enum.TryParse<ListingStatus>(value, ignoreCase: true, out var status)
        && Enum.IsDefined(status)
            ? status
            : null;
}
