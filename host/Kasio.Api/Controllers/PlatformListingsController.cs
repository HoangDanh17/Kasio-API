using Kasio.Application.Listings.Commands.ApproveListing;
using Kasio.Application.Listings.Commands.RejectListing;
using Kasio.Application.Listings.Queries.GetModerationQueue;
using Kasio.Contracts.Listing;
using Kasio.Domain.Permissions;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Kasio.Api.Controllers;

[Route("api/platform/listings")]
public sealed class PlatformListingsController(ISender mediator) : ApiController
{
    [HttpGet]
    [Authorize(Policy = PermissionCatalog.PlatformListingModerate)]
    public async Task<IActionResult> GetQueue(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken ct = default)
    {
        if (CurrentUserId is not { } actorId)
            return Unauthorized();

        var result = await mediator.Send(
            new GetModerationQueueQuery(actorId, page, pageSize), ct);

        return result.Match(value => Ok(value), errors => Problem(errors));
    }

    [HttpPost("{id:guid}/approve")]
    [Authorize(Policy = PermissionCatalog.PlatformListingModerate)]
    public async Task<IActionResult> Approve(Guid id, CancellationToken ct)
    {
        if (CurrentUserId is not { } actorId)
            return Unauthorized();

        var result = await mediator.Send(new ApproveListingCommand(id, actorId), ct);
        return result.Match(value => Ok(value), errors => Problem(errors));
    }

    [HttpPost("{id:guid}/reject")]
    [Authorize(Policy = PermissionCatalog.PlatformListingModerate)]
    public async Task<IActionResult> Reject(
        Guid id, RejectListingRequest request, CancellationToken ct)
    {
        if (CurrentUserId is not { } actorId)
            return Unauthorized();

        var result = await mediator.Send(
            new RejectListingCommand(id, request.Reason, actorId), ct);

        return result.Match(value => Ok(value), errors => Problem(errors));
    }
}
