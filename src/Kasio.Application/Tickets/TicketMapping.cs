using Kasio.Contracts.Ticket;
using Kasio.Domain.Tickets;

namespace Kasio.Application.Tickets;

internal static class TicketMapping
{
    public static TicketResponse ToResponse(Ticket ticket) => new(
        ticket.Id.Value,
        ticket.TenantId.Value,
        ticket.RoomId.Value,
        ticket.LeaseId.Value,
        ticket.RoomCode,
        ticket.Title,
        ticket.Description,
        ticket.Priority.ToString(),
        ticket.Status.ToString(),
        ticket.CreatedAt,
        ticket.UpdatedAt,
        ticket.ResolvedAt);
}
