using ErrorOr;
using Kasio.Application.Tickets;
using Kasio.Contracts.Common;
using Kasio.Contracts.Ticket;
using Kasio.Domain.Repositories;
using Kasio.Domain.Users;
using MediatR;

namespace Kasio.Application.Tickets.Queries.GetTickets;

public sealed class GetTicketsQueryHandler(
    IUserRepository userRepository,
    ITicketRepository ticketRepository)
    : IRequestHandler<GetTicketsQuery, ErrorOr<PagedResponse<TicketResponse>>>
{
    public async Task<ErrorOr<PagedResponse<TicketResponse>>> Handle(
        GetTicketsQuery request, CancellationToken cancellationToken)
    {
        var actor = await userRepository.GetByIdAsync(new UserId(request.ActorUserId), cancellationToken);

        if (actor is null)
            return UserErrors.ActorNotFound;

        if (!actor.IsActive)
            return UserErrors.AccountDisabled;

        if (actor.TenantId is not { } tenantId)
            return UserErrors.NoTenant;

        var page = Math.Max(1, request.Page);
        var pageSize = Math.Clamp(request.PageSize <= 0 ? 20 : request.PageSize, 1, 100);

        var tickets = await ticketRepository.GetPageForTenantAsync(
            tenantId, request.Status, request.Search, page, pageSize, cancellationToken);

        var total = await ticketRepository.CountForTenantAsync(
            tenantId, request.Status, request.Search, cancellationToken);

        return new PagedResponse<TicketResponse>(
            page, pageSize, total, tickets.Select(TicketMapping.ToResponse).ToList());
    }
}
