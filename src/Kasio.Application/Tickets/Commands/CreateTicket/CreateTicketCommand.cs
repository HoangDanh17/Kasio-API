using ErrorOr;
using Kasio.Application.Common.Messaging;
using Kasio.Contracts.Ticket;

namespace Kasio.Application.Tickets.Commands.CreateTicket;

public sealed record CreateTicketCommand(
    Guid LeaseId,
    string Title,
    string Description,
    string Priority,
    Guid ActorUserId) : ICommand<TicketResponse>;
