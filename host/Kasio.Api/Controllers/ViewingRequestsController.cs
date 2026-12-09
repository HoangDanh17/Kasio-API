using Kasio.Application.Listings.Commands.UpdateViewingRequestStatus;
using Kasio.Application.Listings.Queries.GetViewingRequests;
using Kasio.Contracts.Listing;
using Kasio.Domain.Listings;
using Kasio.Domain.Permissions;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Kasio.Api.Controllers;

[Route("api/viewing-requests")]
[Authorize]
public sealed class ViewingRequestsController(ISender mediator) : ApiController
{
    [HttpGet]
    [Authorize(Policy = PermissionCatalog.ListingRead)]
    public async Task<IActionResult> GetAll(
        [FromQuery] string? status,
        [FromQuery] Guid? listingId,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken ct = default)
    {
        if (CurrentUserId is not { } actorId)
            return Unauthorized();

        var result = await mediator.Send(
            new GetViewingRequestsQuery(
                actorId, ParseStatus(status), listingId, page, pageSize), ct);

        return result.Match(value => Ok(value), errors => Problem(errors));
    }

    [HttpPut("{id:guid}/status")]
    [Authorize(Policy = PermissionCatalog.ListingWrite)]
    public async Task<IActionResult> UpdateStatus(
        Guid id, UpdateViewingRequestStatusRequest request, CancellationToken ct)
    {
        if (CurrentUserId is not { } actorId)
            return Unauthorized();

        var result = await mediator.Send(
            new UpdateViewingRequestStatusCommand(id, request.Status, actorId), ct);

        return result.Match(value => Ok(value), errors => Problem(errors));
    }

    private static ViewingRequestStatus? ParseStatus(string? value) =>
        Enum.TryParse<ViewingRequestStatus>(value, ignoreCase: true, out var status)
        && Enum.IsDefined(status)
            ? status
            : null;
}
