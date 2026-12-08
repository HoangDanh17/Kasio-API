using ErrorOr;
using Kasio.Application.Invoices.Commands.CreateInvoice;
using Kasio.Application.Invoices.Commands.InvoiceActions;
using Kasio.Application.Invoices.Queries.GetInvoices;
using Kasio.Application.Invoices.Queries.GetInvoiceRooms;
using Kasio.Application.Invoices.Queries.GetMyInvoices;
using Kasio.Contracts.Invoice;
using Kasio.Domain.Invoices;
using Kasio.Domain.Permissions;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Kasio.Api.Controllers;

[Route("api/invoices")]
public sealed class InvoicesController(ISender mediator) : ApiController
{
    [HttpPost]
    [Authorize(Policy = PermissionCatalog.InvoiceCreate)]
    public async Task<IActionResult> Create(CreateInvoiceRequest request, CancellationToken ct)
    {
        if (CurrentUserId is not { } actorId)
            return Unauthorized();

        var command = new CreateInvoiceCommand(
            request.LeaseId,
            request.PeriodYear,
            request.PeriodMonth,
            request.RoomRent,
            request.Electricity,
            request.Water,
            request.ServiceFee,
            request.OtherFee,
            request.DueDate,
            request.Note,
            request.ElectricityUsage,
            request.WaterUsage,
            request.ElectricityUnitPrice,
            request.WaterUnitPrice,
            request.ElectricityPreviousReading,
            request.ElectricityCurrentReading,
            request.WaterPreviousReading,
            request.WaterCurrentReading,
            actorId);

        var result = await mediator.Send(command, ct);

        return result.Match(
            value => StatusCode(StatusCodes.Status201Created, value),
            errors => Problem(errors));
    }

    [HttpGet]
    [Authorize(Policy = PermissionCatalog.InvoiceRead)]
    public async Task<IActionResult> GetAll(
        [FromQuery] string? status,
        [FromQuery] string? search,
        [FromQuery] int? month,
        [FromQuery] int? year,
        [FromQuery] Guid? roomId,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken ct = default)
    {
        if (CurrentUserId is not { } actorId)
            return Unauthorized();

        var result = await mediator.Send(
            new GetInvoicesQuery(
                actorId, ParseStatus(status), search, month, year, roomId, page, pageSize), ct);

        return result.Match(value => Ok(value), errors => Problem(errors));
    }

    [HttpGet("me")]
    [Authorize]
    public async Task<IActionResult> GetMine(
        [FromQuery] string? status,
        [FromQuery] string? search,
        [FromQuery] int? month,
        [FromQuery] int? year,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken ct = default)
    {
        if (CurrentUserId is not { } actorId)
            return Unauthorized();

        var result = await mediator.Send(
            new GetMyInvoicesQuery(actorId, ParseStatus(status), search, month, year, page, pageSize), ct);

        return result.Match(value => Ok(value), errors => Problem(errors));
    }

    [HttpPost("{id:guid}/confirm")]
    [Authorize]
    public Task<IActionResult> Confirm(Guid id, CancellationToken ct) =>
        SendRenterAction(new ConfirmInvoiceCommand(id, CurrentUserId ?? Guid.Empty), ct);

    [HttpPost("{id:guid}/dispute")]
    [Authorize]
    public Task<IActionResult> Dispute(
        Guid id, [FromBody] DisputeInvoiceRequest? request, CancellationToken ct) =>
        SendRenterAction(
            new DisputeInvoiceCommand(id, CurrentUserId ?? Guid.Empty, request?.Reason), ct);

    [HttpPost("{id:guid}/dispute-response")]
    [Authorize(Policy = PermissionCatalog.InvoiceCreate)]
    public async Task<IActionResult> RespondToDispute(
        Guid id, [FromBody] RespondToDisputeRequest? request, CancellationToken ct)
    {
        if (CurrentUserId is not { } actorId)
            return Unauthorized();

        var result = await mediator.Send(
            new RespondToDisputeCommand(id, actorId, request?.Response), ct);
        return result.Match(value => Ok(value), errors => Problem(errors));
    }

    [HttpPost("{id:guid}/extend")]
    [Authorize(Policy = PermissionCatalog.InvoiceCreate)]
    public async Task<IActionResult> ExtendDueDate(
        Guid id, [FromBody] ExtendInvoiceDueDateRequest request, CancellationToken ct)
    {
        if (CurrentUserId is not { } actorId)
            return Unauthorized();

        var result = await mediator.Send(
            new ExtendInvoiceDueDateCommand(id, actorId, request.Days), ct);
        return result.Match(value => Ok(value), errors => Problem(errors));
    }

    [HttpPost("{id:guid}/payment")]
    [Authorize]
    public Task<IActionResult> SubmitPayment(
        Guid id, [FromBody] SubmitInvoicePaymentRequest? request, CancellationToken ct) =>
        SendRenterAction(
            new SubmitInvoicePaymentCommand(id, CurrentUserId ?? Guid.Empty, request?.ProofUrl), ct);

    [HttpPost("{id:guid}/confirm-payment")]
    [Authorize(Policy = PermissionCatalog.PaymentConfirm)]
    public async Task<IActionResult> ConfirmPayment(Guid id, CancellationToken ct)
    {
        if (CurrentUserId is not { } actorId)
            return Unauthorized();

        var result = await mediator.Send(new ConfirmInvoicePaymentCommand(id, actorId), ct);
        return result.Match(value => Ok(value), errors => Problem(errors));
    }

    [HttpPost("{id:guid}/void")]
    [Authorize(Policy = PermissionCatalog.InvoiceCreate)]
    public async Task<IActionResult> Void(Guid id, CancellationToken ct)
    {
        if (CurrentUserId is not { } actorId)
            return Unauthorized();

        var result = await mediator.Send(new VoidInvoiceCommand(id, actorId), ct);
        return result.Match(value => Ok(value), errors => Problem(errors));
    }

    private async Task<IActionResult> SendRenterAction(
        MediatR.IRequest<ErrorOr<InvoiceResponse>> command, CancellationToken ct)
    {
        if (CurrentUserId is null)
            return Unauthorized();

        var result = await mediator.Send(command, ct);
        return result.Match(value => Ok(value), errors => Problem(errors));
    }

    [HttpGet("rooms")]
    [Authorize(Policy = PermissionCatalog.InvoiceRead)]
    public async Task<IActionResult> GetRooms(CancellationToken ct)
    {
        if (CurrentUserId is not { } actorId)
            return Unauthorized();

        var result = await mediator.Send(new GetInvoiceRoomsQuery(actorId), ct);
        return result.Match(value => Ok(value), errors => Problem(errors));
    }

    private static InvoiceStatus? ParseStatus(string? value) =>
        Enum.TryParse<InvoiceStatus>(value, ignoreCase: true, out var status)
        && Enum.IsDefined(status)
            ? status
            : null;
}
