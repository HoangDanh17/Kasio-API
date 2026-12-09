using Kasio.Application.Listings.Commands.CreateViewingRequest;
using Kasio.Application.Listings.Queries.GetMarketplaceListing;
using Kasio.Application.Listings.Queries.SearchMarketplace;
using Kasio.Api.RateLimiting;
using Kasio.Contracts.Listing;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Kasio.Api.Controllers;

[Route("api/marketplace/listings")]
public sealed class MarketplaceController(ISender mediator) : ApiController
{
    [HttpGet]
    [AllowAnonymous]
    [RateLimitPolicy("marketplace-search")]
    public async Task<IActionResult> Search(
        [FromQuery] string? province,
        [FromQuery] string? ward,
        [FromQuery] long? minRent,
        [FromQuery] long? maxRent,
        [FromQuery] decimal? minArea,
        [FromQuery] decimal? maxArea,
        [FromQuery] string? amenities,
        [FromQuery] string? sort,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken ct = default)
    {
        var amenityList = string.IsNullOrWhiteSpace(amenities)
            ? null
            : amenities
                .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .ToList();

        var result = await mediator.Send(
            new SearchMarketplaceQuery(
                province, ward, minRent, maxRent, minArea, maxArea,
                amenityList, sort, page, pageSize),
            ct);

        return result.Match(value => Ok(value), errors => Problem(errors));
    }

    [HttpGet("{id:guid}")]
    [AllowAnonymous]
    [RateLimitPolicy("marketplace-read")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
    {
        var result = await mediator.Send(new GetMarketplaceListingQuery(id), ct);
        return result.Match(value => Ok(value), errors => Problem(errors));
    }

    [HttpPost("{id:guid}/viewing-requests")]
    [AllowAnonymous]
    [RateLimitPolicy("viewing-request")]
    public async Task<IActionResult> CreateViewingRequest(
        Guid id, CreateViewingRequestRequest request, CancellationToken ct)
    {
        var result = await mediator.Send(
            new CreateViewingRequestCommand(
                id, request.Name, request.Phone, request.Message, request.DesiredAt),
            ct);

        return result.Match(
            value => StatusCode(StatusCodes.Status201Created, value),
            errors => Problem(errors));
    }
}
