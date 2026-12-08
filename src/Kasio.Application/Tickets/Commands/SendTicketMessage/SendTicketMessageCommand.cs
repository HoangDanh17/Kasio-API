using ErrorOr;
using Kasio.Application.Common.Messaging;
using Kasio.Contracts.Ticket;

namespace Kasio.Application.Tickets.Commands.SendTicketMessage;

public sealed record SendTicketMessageCommand(
    Guid TicketId, Guid ActorUserId, string Body) : ICommand<TicketMessageResponse>;
