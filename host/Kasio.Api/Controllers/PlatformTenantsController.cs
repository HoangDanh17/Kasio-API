using Kasio.Application.Tenants.Commands.CreateTenantWithProperty;
using Kasio.Application.Tenants.Queries.GetPlatformTenants;
using Kasio.Application.Tenants.Queries.GetTenantById;
using Kasio.Contracts.Tenant;
using Kasio.Domain.Permissions;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Kasio.Api.Controllers;

/// <summary>
/// Bề mặt Platform Admin: tạo tenant + property + tài khoản Owner trong một lần gọi.
/// </summary>
[Route("api/platform/tenants")]
public sealed class PlatformTenantsController(ISender mediator) : ApiController
{
    [HttpPost]
    [Authorize(Policy = PermissionCatalog.PlatformPropertyManage)]
    public async Task<IActionResult> Create(CreateTenantRequest request, CancellationToken ct)
    {
        if (CurrentUserId is not { } actorId)
            return Unauthorized();

        var command = new CreateTenantWithPropertyCommand(
            request.TenantName,
            request.Property,
            request.Owner,
            actorId);

        var result = await mediator.Send(command, ct);

        return result.Match(
            value => StatusCode(StatusCodes.Status201Created, value),
            errors => Problem(errors));
    }

    [HttpGet]
    [Authorize(Policy = PermissionCatalog.PlatformPropertyManage)]
    public async Task<IActionResult> GetAll(
        [FromQuery] string? search,
        [FromQuery] string? status,
        [FromQuery] bool? hasOwner,
        [FromQuery] DateTime? createdFrom,
        [FromQuery] DateTime? createdTo,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        CancellationToken ct = default)
    {
        var result = await mediator.Send(
            new GetPlatformTenantsQuery(
                search,
                status,
                hasOwner,
                createdFrom,
                createdTo,
                page,
                pageSize),
            ct);
        return result.Match(value => Ok(value), errors => Problem(errors));
    }

    [HttpGet("{id:guid}")]
    [Authorize(Policy = PermissionCatalog.PlatformPropertyManage)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
    {
        var result = await mediator.Send(new GetTenantByIdQuery(id), ct);
        return result.Match(value => Ok(value), errors => Problem(errors));
    }
}
