using Kasio.Application.Tickets.Commands.CreateTicket;
using Kasio.Application.Tickets.Commands.UpdateTicketStatus;
using Kasio.Application.Tickets.Commands.SendTicketMessage;
using Kasio.Application.Tickets.Queries.GetMyTickets;
using Kasio.Application.Tickets.Queries.GetTicketMessages;
using Kasio.Application.Tickets.Queries.GetTickets;
using Kasio.Contracts.Ticket;
using Kasio.Domain.Permissions;
using Kasio.Domain.Tickets;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Kasio.Api.Controllers;

[Route("api/tickets")]
public sealed class TicketsController(ISender mediator) : ApiController
{
    [HttpPost]
    [Authorize]
    public async Task<IActionResult> Create(CreateTicketRequest request, CancellationToken ct)
    {
        if (CurrentUserId is not { } actorId)
            return Unauthorized();

        var result = await mediator.Send(
            new CreateTicketCommand(
                request.LeaseId, request.Title, request.Description, request.Priority, actorId),
            ct);

        return result.Match(
            value => StatusCode(StatusCodes.Status201Created, value),
            errors => Problem(errors));
    }

    [HttpGet]
    [Authorize(Policy = PermissionCatalog.TicketRead)]
    public async Task<IActionResult> GetAll(
        [FromQuery] string? status,
        [FromQuery] string? search,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken ct = default)
    {
        if (CurrentUserId is not { } actorId)
            return Unauthorized();

        var result = await mediator.Send(
            new GetTicketsQuery(actorId, ParseStatus(status), search, page, pageSize), ct);

        return result.Match(value => Ok(value), errors => Problem(errors));
    }

    [HttpGet("me")]
    [Authorize]
    public async Task<IActionResult> GetMine(
        [FromQuery] string? status,
        [FromQuery] string? search,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken ct = default)
    {
        if (CurrentUserId is not { } actorId)
            return Unauthorized();

        var result = await mediator.Send(
            new GetMyTicketsQuery(actorId, ParseStatus(status), search, page, pageSize), ct);

        return result.Match(value => Ok(value), errors => Problem(errors));
    }

    [HttpPut("{id:guid}/status")]
    [Authorize(Policy = PermissionCatalog.TicketUpdate)]
    public async Task<IActionResult> UpdateStatus(
        Guid id, UpdateTicketStatusRequest request, CancellationToken ct)
    {
        if (CurrentUserId is not { } actorId)
            return Unauthorized();

        var result = await mediator.Send(
            new UpdateTicketStatusCommand(id, request.Status, actorId), ct);

        return result.Match(value => Ok(value), errors => Problem(errors));
    }

    [HttpGet("{id:guid}/messages")]
    [Authorize]
    public async Task<IActionResult> GetMessages(Guid id, CancellationToken ct)
    {
        if (CurrentUserId is not { } actorId)
            return Unauthorized();

        var result = await mediator.Send(new GetTicketMessagesQuery(id, actorId), ct);
        return result.Match(value => Ok(value), errors => Problem(errors));
    }

    [HttpPost("{id:guid}/messages")]
    [Authorize]
    public async Task<IActionResult> SendMessage(
        Guid id, SendTicketMessageRequest request, CancellationToken ct)
    {
        if (CurrentUserId is not { } actorId)
            return Unauthorized();

        var result = await mediator.Send(
            new SendTicketMessageCommand(id, actorId, request.Body), ct);

        return result.Match(
            value => StatusCode(StatusCodes.Status201Created, value),
            errors => Problem(errors));
    }

    private static TicketStatus? ParseStatus(string? value) =>
        Enum.TryParse<TicketStatus>(value, ignoreCase: true, out var status)
        && Enum.IsDefined(status)
            ? status
            : null;
}
