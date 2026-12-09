using ErrorOr;
using Kasio.Application.Tickets;
using Kasio.Contracts.Ticket;
using Kasio.Domain.Leases;
using Kasio.Domain.Notifications;
using Kasio.Domain.Repositories;
using Kasio.Domain.Rooms;
using Kasio.Domain.Tickets;
using Kasio.Domain.Users;
using MediatR;

namespace Kasio.Application.Tickets.Commands.CreateTicket;

public sealed class CreateTicketCommandHandler(
    ILeaseRepository leaseRepository,
    IRoomRepository roomRepository,
    ITicketRepository ticketRepository,
    ITenantRepository tenantRepository,
    INotificationRepository notificationRepository)
    : IRequestHandler<CreateTicketCommand, ErrorOr<TicketResponse>>
{
    public async Task<ErrorOr<TicketResponse>> Handle(
        CreateTicketCommand request, CancellationToken cancellationToken)
    {
        var renter = new UserId(request.ActorUserId);

        var lease = await leaseRepository.GetByIdForRenterAsync(
            new LeaseId(request.LeaseId), renter, cancellationToken);

        if (lease is null)
            return LeaseErrors.NotFound;

        if (lease.Status is not (LeaseStatus.Active or LeaseStatus.EndingSoon))
            return TicketErrors.InvalidStatusTransition;

        var room = await roomRepository.GetByIdForTenantAsync(
            lease.RoomId, lease.TenantId, cancellationToken);

        if (room is null)
            return RoomErrors.NotFound;

        if (!Enum.TryParse<TicketPriority>(request.Priority, ignoreCase: true, out var priority)
            || !Enum.IsDefined(priority))
            priority = TicketPriority.Normal;

        var created = Ticket.Create(
            lease.TenantId,
            room.Id,
            lease.Id,
            renter,
            room.Code,
            request.Title,
            request.Description,
            priority);

        if (created.IsError)
            return created.Errors;

        await ticketRepository.AddAsync(created.Value, cancellationToken);

        var tenant = await tenantRepository.GetByIdAsync(lease.TenantId, cancellationToken);

        if (tenant?.OwnerUserId is { } ownerId)
        {
            await notificationRepository.AddAsync(
                Notification.Create(
                    ownerId,
                    lease.TenantId,
                    NotificationType.TicketCreated,
                    "Có báo hư hỏng mới",
                    $"{room.Code}: {created.Value.Title}",
                    "/owner/tickets"),
                cancellationToken);
        }

        return TicketMapping.ToResponse(created.Value);
    }
}
