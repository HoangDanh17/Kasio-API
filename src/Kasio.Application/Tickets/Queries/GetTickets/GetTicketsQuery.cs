using ErrorOr;
using Kasio.Application.Common.Messaging;
using Kasio.Contracts.Common;
using Kasio.Contracts.Ticket;
using Kasio.Domain.Tickets;

namespace Kasio.Application.Tickets.Queries.GetTickets;

public sealed record GetTicketsQuery(
    Guid ActorUserId,
    TicketStatus? Status,
    string? Search,
    int Page,
    int PageSize) : IQuery<PagedResponse<TicketResponse>>;
