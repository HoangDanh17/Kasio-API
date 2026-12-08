using Kasio.Application.LeaseTemplates.Commands.ArchiveLeaseTemplate;
using Kasio.Application.LeaseTemplates.Commands.CreateLeaseTemplate;
using Kasio.Application.LeaseTemplates.Commands.PublishLeaseTemplate;
using Kasio.Application.LeaseTemplates.Queries.GetAvailableLeaseTemplates;
using Kasio.Application.LeaseTemplates.Queries.GetLeaseTemplates;
using Kasio.Contracts.Lease;
using Kasio.Domain.Leases;
using Kasio.Domain.Permissions;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Kasio.Api.Controllers;

[Route("api/lease-templates")]
public sealed class LeaseTemplatesController(ISender mediator) : ApiController
{
    [HttpPost]
    [Authorize(Policy = PermissionCatalog.LeaseTemplateManage)]
    public async Task<IActionResult> Create(CreateLeaseTemplateRequest request, CancellationToken ct)
    {
        if (CurrentUserId is not { } actorId)
            return Unauthorized();

        var result = await mediator.Send(new CreateLeaseTemplateCommand(
            LeaseTemplateScope.Tenant, request.Code, request.Name, request.Body, actorId), ct);

        return result.Match(
            value => StatusCode(StatusCodes.Status201Created, value),
            errors => Problem(errors));
    }

    [HttpGet("available")]
    [Authorize(Policy = PermissionCatalog.LeaseCreate)]
    public async Task<IActionResult> GetAvailable(CancellationToken ct)
    {
        if (CurrentUserId is not { } actorId)
            return Unauthorized();

        var result = await mediator.Send(new GetAvailableLeaseTemplatesQuery(actorId), ct);

        return result.Match(value => Ok(value), errors => Problem(errors));
    }

    [HttpGet]
    [Authorize(Policy = PermissionCatalog.LeaseTemplateManage)]
    public async Task<IActionResult> GetAll(CancellationToken ct)
    {
        if (CurrentUserId is not { } actorId)
            return Unauthorized();

        var result = await mediator.Send(
            new GetLeaseTemplatesQuery(LeaseTemplateScope.Tenant, actorId), ct);

        return result.Match(value => Ok(value), errors => Problem(errors));
    }

    [HttpPost("{id:guid}/publish")]
    [Authorize(Policy = PermissionCatalog.LeaseTemplateManage)]
    public async Task<IActionResult> Publish(Guid id, CancellationToken ct)
    {
        if (CurrentUserId is not { } actorId)
            return Unauthorized();

        var result = await mediator.Send(
            new PublishLeaseTemplateCommand(id, actorId), ct);

        return result.Match(value => Ok(value), errors => Problem(errors));
    }

    [HttpPost("{id:guid}/archive")]
    [Authorize(Policy = PermissionCatalog.LeaseTemplateManage)]
    public async Task<IActionResult> Archive(Guid id, CancellationToken ct)
    {
        if (CurrentUserId is not { } actorId)
            return Unauthorized();

        var result = await mediator.Send(
            new ArchiveLeaseTemplateCommand(id, actorId), ct);

        return result.Match(value => Ok(value), errors => Problem(errors));
    }
}
