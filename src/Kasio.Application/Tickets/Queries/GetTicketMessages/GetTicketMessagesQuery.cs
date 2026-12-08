using ErrorOr;
using Kasio.Application.Common.Messaging;
using Kasio.Contracts.Ticket;

namespace Kasio.Application.Tickets.Queries.GetTicketMessages;

public sealed record GetTicketMessagesQuery(
    Guid TicketId, Guid ActorUserId) : IQuery<IReadOnlyList<TicketMessageResponse>>;
