using ErrorOr;
using Kasio.Application.ConditionReports.Commands;
using Kasio.Application.ConditionReports.Queries;
using Kasio.Contracts.ConditionReport;
using Kasio.Domain.Permissions;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Kasio.Api.Controllers;

[Route("api/condition-reports")]
[Authorize]
public sealed class ConditionReportsController(ISender mediator) : ApiController
{
    [HttpPost]
    [Authorize(Policy = PermissionCatalog.ConditionWrite)]
    public async Task<IActionResult> Create(
        CreateConditionReportRequest request, CancellationToken ct)
    {
        if (CurrentUserId is not { } actorId)
            return Unauthorized();

        var result = await mediator.Send(
            new CreateConditionReportCommand(
                request.LeaseId, request.Type, request.Note, request.Items, actorId),
            ct);

        return result.Match(
            value => StatusCode(StatusCodes.Status201Created, value),
            errors => Problem(errors));
    }

    [HttpPut("{id:guid}")]
    [Authorize(Policy = PermissionCatalog.ConditionWrite)]
    public async Task<IActionResult> Update(
        Guid id, UpdateConditionReportRequest request, CancellationToken ct)
    {
        if (CurrentUserId is not { } actorId)
            return Unauthorized();

        var result = await mediator.Send(
            new UpdateConditionReportCommand(id, request.Note, request.Items, actorId), ct);

        return result.Match(value => Ok(value), errors => Problem(errors));
    }

    [HttpPost("{id:guid}/submit")]
    [Authorize(Policy = PermissionCatalog.ConditionWrite)]
    public Task<IActionResult> Submit(Guid id, CancellationToken ct) =>
        SendAsync(new SubmitConditionReportCommand(id, CurrentUserId ?? Guid.Empty), ct);

    [HttpPost("{id:guid}/confirm")]
    [Authorize]
    public Task<IActionResult> Confirm(Guid id, CancellationToken ct) =>
        SendAsync(new ConfirmConditionReportCommand(id, CurrentUserId ?? Guid.Empty), ct);

    [HttpPost("{id:guid}/dispute")]
    [Authorize]
    public Task<IActionResult> Dispute(
        Guid id, [FromBody] DisputeConditionReportRequest? request, CancellationToken ct) =>
        SendAsync(
            new DisputeConditionReportCommand(id, request?.Reason, CurrentUserId ?? Guid.Empty), ct);

    [HttpPost("{id:guid}/force-lock")]
    [Authorize(Policy = PermissionCatalog.ConditionWrite)]
    public Task<IActionResult> ForceLock(Guid id, CancellationToken ct) =>
        SendAsync(new ForceLockConditionReportCommand(id, CurrentUserId ?? Guid.Empty), ct);

    [HttpGet]
    public async Task<IActionResult> GetForLease(
        [FromQuery] Guid leaseId, CancellationToken ct)
    {
        if (CurrentUserId is not { } actorId)
            return Unauthorized();

        var result = await mediator.Send(new GetConditionReportsQuery(leaseId, actorId), ct);
        return result.Match(value => Ok(value), errors => Problem(errors));
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
    {
        if (CurrentUserId is not { } actorId)
            return Unauthorized();

        var result = await mediator.Send(new GetConditionReportQuery(id, actorId), ct);
        return result.Match(value => Ok(value), errors => Problem(errors));
    }

    [HttpGet("{id:guid}/pdf")]
    public async Task<IActionResult> GetPdf(Guid id, CancellationToken ct)
    {
        if (CurrentUserId is not { } actorId)
            return Unauthorized();

        var result = await mediator.Send(new GetConditionReportPdfQuery(id, actorId), ct);

        return result.Match(
            value => File(value.Content, "application/pdf", value.FileName),
            errors => Problem(errors));
    }

    private async Task<IActionResult> SendAsync(
        MediatR.IRequest<ErrorOr<ConditionReportResponse>> command, CancellationToken ct)
    {
        var result = await mediator.Send(command, ct);
        return result.Match(value => Ok(value), errors => Problem(errors));
    }
}
