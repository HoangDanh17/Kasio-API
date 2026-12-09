using Kasio.Application.Properties.Queries.GetPlatformPropertyOverview;
using Kasio.Domain.Permissions;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Kasio.Api.Controllers;

[Route("api/platform/properties")]
public sealed class PlatformPropertiesController(ISender mediator) : ApiController
{
    [HttpGet("{id:guid}")]
    [Authorize(Policy = PermissionCatalog.PlatformPropertyManage)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
    {
        var result = await mediator.Send(new GetPlatformPropertyOverviewQuery(id), ct);
        return result.Match(value => Ok(value), errors => Problem(errors));
    }
}
