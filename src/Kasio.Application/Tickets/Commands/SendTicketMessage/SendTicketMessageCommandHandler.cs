using ErrorOr;
using Kasio.Contracts.Ticket;
using Kasio.Domain.Repositories;
using Kasio.Domain.Tickets;
using Kasio.Domain.Users;
using MediatR;

namespace Kasio.Application.Tickets.Commands.SendTicketMessage;

public sealed class SendTicketMessageCommandHandler(
    IUserRepository userRepository,
    ITicketRepository ticketRepository)
    : IRequestHandler<SendTicketMessageCommand, ErrorOr<TicketMessageResponse>>
{
    public async Task<ErrorOr<TicketMessageResponse>> Handle(
        SendTicketMessageCommand request, CancellationToken cancellationToken)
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

        var canWrite = ticket.RequesterUserId == actor.Id
            || (actor.TenantId is { } tenantId && tenantId == ticket.TenantId);

        if (!canWrite)
            return TicketErrors.NotFound;

        var created = TicketMessage.Create(
            ticket.TenantId, ticket.Id, actor.Id, request.Body);

        if (created.IsError)
            return created.Errors;

        await ticketRepository.AddMessageAsync(created.Value, cancellationToken);

        return new TicketMessageResponse(
            created.Value.Id.Value,
            ticket.Id.Value,
            actor.Id.Value,
            actor.FullName,
            created.Value.Body,
            ticket.RequesterUserId == actor.Id,
            created.Value.CreatedAt);
    }
}
