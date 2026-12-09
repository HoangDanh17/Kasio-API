#pragma warning disable MA0048
using ErrorOr;
using Kasio.Application.Common.Messaging;
using Kasio.Application.Tickets;
using Kasio.Contracts.Ticket;
using Kasio.Domain.Notifications;
using Kasio.Domain.Repositories;
using Kasio.Domain.Tickets;
using Kasio.Domain.Users;
using MediatR;

namespace Kasio.Application.Tickets.Commands.UpdateTicketStatus;

public sealed record UpdateTicketStatusCommand(
    Guid TicketId,
    string Status,
    Guid ActorUserId) : ICommand<TicketResponse>;

public sealed class UpdateTicketStatusCommandHandler(
    IUserRepository userRepository,
    ITicketRepository ticketRepository,
    INotificationRepository notificationRepository)
    : IRequestHandler<UpdateTicketStatusCommand, ErrorOr<TicketResponse>>
{
    public async Task<ErrorOr<TicketResponse>> Handle(
        UpdateTicketStatusCommand request, CancellationToken cancellationToken)
    {
        var actor = await userRepository.GetByIdAsync(new UserId(request.ActorUserId), cancellationToken);

        if (actor is null)
            return UserErrors.ActorNotFound;

        if (!actor.IsActive)
            return UserErrors.AccountDisabled;

        if (actor.TenantId is not { } tenantId)
            return UserErrors.NoTenant;

        var ticket = await ticketRepository.GetByIdForTenantAsync(
            new TicketId(request.TicketId), tenantId, cancellationToken);

        if (ticket is null)
            return TicketErrors.NotFound;

        if (!Enum.TryParse<TicketStatus>(request.Status, ignoreCase: true, out var status)
            || !Enum.IsDefined(status))
            return TicketErrors.InvalidStatus;

        var changed = ticket.ChangeStatus(status);

        if (changed.IsError)
            return changed.Errors;

        await notificationRepository.AddAsync(
            Notification.Create(
                ticket.RequesterUserId,
                ticket.TenantId,
                NotificationType.TicketUpdated,
                "Cập nhật yêu cầu hỗ trợ",
                $"{ticket.RoomCode}: {ticket.Title} → {ticket.Status}",
                "/renter/tickets"),
            cancellationToken);

        return TicketMapping.ToResponse(ticket);
    }
}
