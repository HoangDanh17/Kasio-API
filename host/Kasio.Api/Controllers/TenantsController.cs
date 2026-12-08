using Kasio.Application.Tenants.Queries.GetMyTenant;
using Kasio.Domain.Permissions;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Kasio.Api.Controllers;

/// <summary>Dữ liệu tenant của chính người đang đăng nhập (Owner/Manager).</summary>
[Route("api/tenants")]
public sealed class TenantsController(ISender mediator) : ApiController
{
    [HttpGet("me")]
    [Authorize(Policy = PermissionCatalog.TenantSettingsRead)]
    public async Task<IActionResult> GetMine(CancellationToken ct)
    {
        if (CurrentUserId is not { } actorId)
            return Unauthorized();

        var result = await mediator.Send(new GetMyTenantQuery(actorId), ct);

        return result.Match(value => Ok(value), errors => Problem(errors));
    }
}
