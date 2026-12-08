using ErrorOr;
using Kasio.Application.Tickets;
using Kasio.Contracts.Common;
using Kasio.Contracts.Ticket;
using Kasio.Domain.Repositories;
using Kasio.Domain.Users;
using MediatR;

namespace Kasio.Application.Tickets.Queries.GetMyTickets;

public sealed class GetMyTicketsQueryHandler(ITicketRepository ticketRepository)
    : IRequestHandler<GetMyTicketsQuery, ErrorOr<PagedResponse<TicketResponse>>>
{
    public async Task<ErrorOr<PagedResponse<TicketResponse>>> Handle(
        GetMyTicketsQuery request, CancellationToken cancellationToken)
    {
        var page = Math.Max(1, request.Page);
        var pageSize = Math.Clamp(request.PageSize <= 0 ? 20 : request.PageSize, 1, 100);
        var renterId = new UserId(request.RenterUserId);

        var tickets = await ticketRepository.GetPageForRenterAsync(
            renterId, request.Status, request.Search, page, pageSize, cancellationToken);

        var total = await ticketRepository.CountForRenterAsync(
            renterId, request.Status, request.Search, cancellationToken);

        return new PagedResponse<TicketResponse>(
            page, pageSize, total, tickets.Select(TicketMapping.ToResponse).ToList());
    }
}
