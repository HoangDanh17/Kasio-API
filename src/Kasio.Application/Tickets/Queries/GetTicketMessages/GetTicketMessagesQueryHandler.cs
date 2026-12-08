using ErrorOr;
using Kasio.Contracts.Ticket;
using Kasio.Domain.Repositories;
using Kasio.Domain.Tickets;
using Kasio.Domain.Users;
using MediatR;

namespace Kasio.Application.Tickets.Queries.GetTicketMessages;

public sealed class GetTicketMessagesQueryHandler(
    IUserRepository userRepository,
    ITicketRepository ticketRepository)
    : IRequestHandler<GetTicketMessagesQuery, ErrorOr<IReadOnlyList<TicketMessageResponse>>>
{
    public async Task<ErrorOr<IReadOnlyList<TicketMessageResponse>>> Handle(
        GetTicketMessagesQuery request, CancellationToken cancellationToken)
    {
        var actor = await userRepository.GetByIdAsync(
            new UserId(request.ActorUserId), cancellationToken);

        if (actor is null)
            return UserErrors.ActorNotFound;

        if (!actor.IsActive)
            return UserErrors.AccountDisabled;

        var ticket = await ticketRepository.GetByIdAsync(
            new TicketId(request.TicketId), cancellationToken);

        if (ticket is null)
            return TicketErrors.NotFound;

        var canRead = ticket.RequesterUserId == actor.Id
            || (actor.TenantId is { } tenantId && tenantId == ticket.TenantId);

        if (!canRead)
            return TicketErrors.NotFound;

        var messages = await ticketRepository.GetMessagesAsync(
            ticket.TenantId, ticket.Id, cancellationToken);

        var result = new List<TicketMessageResponse>(messages.Count);

        foreach (var message in messages)
        {
            var sender = await userRepository.GetByIdAsync(
                message.SenderUserId, cancellationToken);

            result.Add(new TicketMessageResponse(
                message.Id.Value,
                ticket.Id.Value,
                message.SenderUserId.Value,
                sender?.FullName ?? "Người dùng",
                message.Body,
                message.SenderUserId == ticket.RequesterUserId,
                message.CreatedAt));
        }

        return result;
    }
}
