using Kasio.Application.Permissions.Commands.UpdatePlatformUserPermissions;
using Kasio.Application.Permissions.Commands.UpdateUserPermissions;
using Kasio.Application.Permissions.Queries.GetPlatformUserPermissions;
using Kasio.Contracts.User;
using Kasio.Domain.Permissions;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Kasio.Api.Controllers;

/// <summary>Quyền của tài khoản Platform Admin — xem và chỉnh override toàn bộ quyền.</summary>
[Route("api/platform/users")]
public sealed class PlatformUsersController(ISender mediator) : ApiController
{
    [HttpGet("{id:guid}/permissions")]
    [Authorize(Policy = PermissionCatalog.PlatformPermissionManage)]
    public async Task<IActionResult> GetPermissions(Guid id, CancellationToken ct)
    {
        var result = await mediator.Send(new GetPlatformUserPermissionsQuery(id), ct);
        return Ok(result);
    }

    [HttpPut("{id:guid}/permissions")]
    [Authorize(Policy = PermissionCatalog.PlatformPermissionManage)]
    public async Task<IActionResult> UpdatePermissions(
        Guid id, UpdateUserPermissionsRequest request, CancellationToken ct)
    {
        if (CurrentUserId is not { } actorId)
            return Unauthorized();

        var command = new UpdatePlatformUserPermissionsCommand(
            id,
            request.Changes.Select(change => new PermissionChangeItem(change.PermissionId, change.Effect)).ToList(),
            actorId);

        var result = await mediator.Send(command, ct);

        return result.Match(_ => NoContent(), errors => Problem(errors));
    }
}
