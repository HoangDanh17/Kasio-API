using Kasio.Application.Audit.Queries.GetAuditLogById;
using Kasio.Application.Audit.Queries.GetAuditLogs;
using Kasio.Domain.Permissions;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Kasio.Api.Controllers;

[Route("api/audit-logs")]
[Authorize(Policy = PermissionCatalog.AuditRead)]
public sealed class AuditLogsController(ISender mediator) : ApiController
{
    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] Guid? actorUserId,
        [FromQuery] string? action,
        [FromQuery] string? search,
        [FromQuery] DateTime? from,
        [FromQuery] DateTime? to,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken ct = default)
    {
        if (CurrentUserId is not { } actorId)
            return Unauthorized();

        var result = await mediator.Send(
            new GetAuditLogsQuery(
                actorId, actorUserId, action, search, from, to, page, pageSize),
            ct);

        return result.Match(value => Ok(value), errors => Problem(errors));
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
    {
        if (CurrentUserId is not { } actorId)
            return Unauthorized();

        var result = await mediator.Send(new GetAuditLogByIdQuery(id, actorId), ct);
        return result.Match(value => Ok(value), errors => Problem(errors));
    }
}
