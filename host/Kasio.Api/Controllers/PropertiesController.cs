using Kasio.Application.Properties.Queries.GetMyProperties;
using Kasio.Domain.Permissions;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Kasio.Api.Controllers;

/// <summary>Property thuộc tenant của người đang đăng nhập.</summary>
[Route("api/properties")]
public sealed class PropertiesController(ISender mediator) : ApiController
{
    [HttpGet]
    [Authorize(Policy = PermissionCatalog.PropertyRead)]
    public async Task<IActionResult> GetMine(CancellationToken ct)
    {
        if (CurrentUserId is not { } actorId)
            return Unauthorized();

        var result = await mediator.Send(new GetMyPropertiesQuery(actorId), ct);

        return result.Match(value => Ok(value), errors => Problem(errors));
    }
}
