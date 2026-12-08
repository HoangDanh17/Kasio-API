using Kasio.Application.Reports.Queries.GetTenantOverview;
using Kasio.Domain.Permissions;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Kasio.Api.Controllers;

[Route("api/reports")]
public sealed class ReportsController(ISender mediator) : ApiController
{
    [HttpGet("overview")]
    [Authorize(Policy = PermissionCatalog.TenantSettingsRead)]
    public async Task<IActionResult> GetOverview(CancellationToken ct)
    {
        if (CurrentUserId is not { } actorId)
            return Unauthorized();

        var result = await mediator.Send(new GetTenantOverviewQuery(actorId), ct);
        return result.Match(value => Ok(value), errors => Problem(errors));
    }
}
