using ErrorOr;
using Kasio.Application.MeterReadings.Commands.ConfirmMeterReading;
using Kasio.Application.MeterReadings.Commands.CreateMeterReading;
using Kasio.Application.MeterReadings.Commands.DisputeMeterReading;
using Kasio.Application.MeterReadings.Commands.RespondToMeterDispute;
using Kasio.Application.MeterReadings.Commands.SubmitMeterReading;
using Kasio.Application.MeterReadings.Commands.UpdateMeterReading;
using Kasio.Application.MeterReadings.Queries.GetMeterReadings;
using Kasio.Application.MeterReadings.Queries.GetMyMeterReadings;
using Kasio.Contracts.MeterReading;
using Kasio.Domain.MeterReadings;
using Kasio.Domain.Permissions;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Kasio.Api.Controllers;

[Route("api/meter-readings")]
public sealed class MeterReadingsController(ISender mediator) : ApiController
{
    [HttpPost]
    [Authorize(Policy = PermissionCatalog.MeterWrite)]
    public async Task<IActionResult> Create(
        CreateMeterReadingRequest request, CancellationToken ct)
    {
        if (CurrentUserId is not { } actorId)
            return Unauthorized();

        var command = new CreateMeterReadingCommand(
            request.LeaseId,
            request.PeriodYear,
            request.PeriodMonth,
            request.ElectricityPreviousReading,
            request.ElectricityCurrentReading,
            request.WaterPreviousReading,
            request.WaterCurrentReading,
            request.ElectricityUnitPrice,
            request.WaterUnitPrice,
            request.ElectricityPhotoUrl,
            request.WaterPhotoUrl,
            request.MeterReplaced,
            request.Note,
            actorId);

        var result = await mediator.Send(command, ct);

        return result.Match(
            value => StatusCode(StatusCodes.Status201Created, value),
            errors => Problem(errors));
    }

    [HttpPut("{id:guid}")]
    [Authorize(Policy = PermissionCatalog.MeterWrite)]
    public async Task<IActionResult> Update(
        Guid id, UpdateMeterReadingRequest request, CancellationToken ct)
    {
        if (CurrentUserId is not { } actorId)
            return Unauthorized();

        var command = new UpdateMeterReadingCommand(
            id,
            request.PeriodYear,
            request.PeriodMonth,
            request.ElectricityPreviousReading,
            request.ElectricityCurrentReading,
            request.WaterPreviousReading,
            request.WaterCurrentReading,
            request.ElectricityUnitPrice,
            request.WaterUnitPrice,
            request.ElectricityPhotoUrl,
            request.WaterPhotoUrl,
            request.MeterReplaced,
            request.Note,
            actorId);

        var result = await mediator.Send(command, ct);
        return result.Match(value => Ok(value), errors => Problem(errors));
    }

    [HttpPost("{id:guid}/submit")]
    [Authorize(Policy = PermissionCatalog.MeterWrite)]
    public async Task<IActionResult> Submit(Guid id, CancellationToken ct)
    {
        if (CurrentUserId is not { } actorId)
            return Unauthorized();

        var result = await mediator.Send(new SubmitMeterReadingCommand(id, actorId), ct);
        return result.Match(value => Ok(value), errors => Problem(errors));
    }

    [HttpGet]
    [Authorize(Policy = PermissionCatalog.MeterRead)]
    public async Task<IActionResult> GetAll(
        [FromQuery] string? status,
        [FromQuery] Guid? roomId,
        [FromQuery] int? year,
        [FromQuery] int? month,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken ct = default)
    {
        if (CurrentUserId is not { } actorId)
            return Unauthorized();

        var result = await mediator.Send(
            new GetMeterReadingsQuery(
                actorId, ParseStatus(status), roomId, year, month, page, pageSize), ct);

        return result.Match(value => Ok(value), errors => Problem(errors));
    }

    [HttpGet("me")]
    [Authorize]
    public async Task<IActionResult> GetMine(
        [FromQuery] string? status,
        [FromQuery] int? year,
        [FromQuery] int? month,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken ct = default)
    {
        if (CurrentUserId is not { } actorId)
            return Unauthorized();

        var result = await mediator.Send(
            new GetMyMeterReadingsQuery(
                actorId, ParseStatus(status), year, month, page, pageSize), ct);

        return result.Match(value => Ok(value), errors => Problem(errors));
    }

    [HttpPost("{id:guid}/confirm")]
    [Authorize]
    public Task<IActionResult> Confirm(Guid id, CancellationToken ct) =>
        SendRenterAction(new ConfirmMeterReadingCommand(id, CurrentUserId ?? Guid.Empty), ct);

    [HttpPost("{id:guid}/dispute")]
    [Authorize]
    public Task<IActionResult> Dispute(
        Guid id, [FromBody] DisputeMeterReadingRequest request, CancellationToken ct) =>
        SendRenterAction(
            new DisputeMeterReadingCommand(id, CurrentUserId ?? Guid.Empty, request.Reason), ct);

    [HttpPost("{id:guid}/dispute-response")]
    [Authorize(Policy = PermissionCatalog.MeterWrite)]
    public async Task<IActionResult> RespondToDispute(
        Guid id, [FromBody] RespondMeterReadingDisputeRequest request, CancellationToken ct)
    {
        if (CurrentUserId is not { } actorId)
            return Unauthorized();

        var result = await mediator.Send(
            new RespondToMeterDisputeCommand(id, actorId, request.Response), ct);

        return result.Match(value => Ok(value), errors => Problem(errors));
    }

    private async Task<IActionResult> SendRenterAction(
        IRequest<ErrorOr<MeterReadingResponse>> command, CancellationToken ct)
    {
        if (CurrentUserId is null)
            return Unauthorized();

        var result = await mediator.Send(command, ct);
        return result.Match(value => Ok(value), errors => Problem(errors));
    }

    private static MeterReadingStatus? ParseStatus(string? value) =>
        Enum.TryParse<MeterReadingStatus>(value, ignoreCase: true, out var status)
        && Enum.IsDefined(status)
            ? status
            : null;
}
