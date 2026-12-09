using Kasio.Application.ConditionReports.Commands;
using Kasio.Application.Leases.Commands.CancelLease;
using Kasio.Application.Leases.Commands.ConfirmLease;
using Kasio.Application.Leases.Commands.CreateLease;
using Kasio.Application.Leases.Commands.RenewLease;
using Kasio.Application.Leases.Commands.TerminateLease;
using Kasio.Application.Leases.Queries.GetLeaseById;
using Kasio.Application.Leases.Queries.GetLeases;
using Kasio.Application.Leases.Queries.GetMyLeases;
using Kasio.Contracts.Lease;
using Kasio.Domain.Leases;
using Kasio.Domain.Permissions;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Kasio.Api.Controllers;

[Route("api/leases")]
public sealed class LeasesController(ISender mediator) : ApiController
{
    [HttpPost]
    [Authorize(Policy = PermissionCatalog.LeaseCreate)]
    public async Task<IActionResult> Create(CreateLeaseRequest request, CancellationToken ct)
    {
        if (CurrentUserId is not { } actorId)
            return Unauthorized();

        var command = new CreateLeaseCommand(
            request.RoomId,
            request.RenterFullName,
            request.RenterEmail,
            request.RenterPhone,
            request.RenterAddress,
            request.RenterGender,
            request.RenterDob,
            request.TemplateId,
            request.StartDate,
            request.EndDate,
            request.Rent,
            request.Deposit,
            request.BillingCycle,
            request.PaymentDueDay,
            actorId);

        var result = await mediator.Send(command, ct);

        return result.Match(
            value => StatusCode(StatusCodes.Status201Created, value),
            errors => Problem(errors));
    }

    [HttpPost("confirm")]
    [AllowAnonymous]
    public async Task<IActionResult> Confirm(ConfirmLeaseRequest request, CancellationToken ct)
    {
        var ip = HttpContext.Connection.RemoteIpAddress?.ToString();
        var device = Request.Headers.UserAgent.ToString();

        var result = await mediator.Send(
            new ConfirmLeaseCommand(request.Token, ip, device), ct);

        return result.Match(value => Ok(value), errors => Problem(errors));
    }

    [HttpGet]
    [Authorize(Policy = PermissionCatalog.LeaseRead)]
    public async Task<IActionResult> GetAll(
        [FromQuery] LeaseStatus? status,
        [FromQuery] string? search,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken ct = default)
    {
        if (CurrentUserId is not { } actorId)
            return Unauthorized();

        var result = await mediator.Send(
            new GetLeasesQuery(actorId, status, search, page, pageSize), ct);

        return result.Match(value => Ok(value), errors => Problem(errors));
    }

    [HttpGet("me")]
    [Authorize]
    public async Task<IActionResult> GetMine(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken ct = default)
    {
        if (CurrentUserId is not { } actorId)
            return Unauthorized();

        var result = await mediator.Send(new GetMyLeasesQuery(actorId, page, pageSize), ct);

        return result.Match(value => Ok(value), errors => Problem(errors));
    }

    [HttpGet("{id:guid}")]
    [Authorize]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
    {
        if (CurrentUserId is not { } actorId)
            return Unauthorized();

        var result = await mediator.Send(new GetLeaseByIdQuery(id, actorId), ct);

        return result.Match(value => Ok(value), errors => Problem(errors));
    }

    [HttpPost("{id:guid}/renew")]
    [Authorize(Policy = PermissionCatalog.LeaseRenew)]
    public async Task<IActionResult> Renew(Guid id, RenewLeaseRequest request, CancellationToken ct)
    {
        if (CurrentUserId is not { } actorId)
            return Unauthorized();

        var result = await mediator.Send(
            new RenewLeaseCommand(id, request.EndDate, request.Rent, request.Reason, actorId), ct);

        return result.Match(value => Ok(value), errors => Problem(errors));
    }

    [HttpPost("{id:guid}/terminate")]
    [Authorize(Policy = PermissionCatalog.LeaseTerminate)]
    public async Task<IActionResult> Terminate(
        Guid id, TerminateLeaseRequest request, CancellationToken ct)
    {
        if (CurrentUserId is not { } actorId)
            return Unauthorized();

        var result = await mediator.Send(
            new TerminateLeaseCommand(id, request.Reason, actorId), ct);

        return result.Match(value => Ok(value), errors => Problem(errors));
    }

    [HttpPost("{id:guid}/cancel")]
    [Authorize(Policy = PermissionCatalog.LeaseCreate)]
    public async Task<IActionResult> Cancel(Guid id, CancelLeaseRequest request, CancellationToken ct)
    {
        if (CurrentUserId is not { } actorId)
            return Unauthorized();

        var result = await mediator.Send(
            new CancelLeaseCommand(id, request.Reason, actorId), ct);

        return result.Match(value => Ok(value), errors => Problem(errors));
    }

    [HttpPost("{id:guid}/handover")]
    [Authorize(Policy = PermissionCatalog.ConditionWrite)]
    public async Task<IActionResult> RecordHandover(Guid id, CancellationToken ct)
    {
        if (CurrentUserId is not { } actorId)
            return Unauthorized();

        var result = await mediator.Send(new RecordLeaseHandoverCommand(id, actorId), ct);
        return result.Match(_ => NoContent(), errors => Problem(errors));
    }
}
