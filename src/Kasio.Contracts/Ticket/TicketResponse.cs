namespace Kasio.Contracts.Ticket;

public sealed record TicketResponse(
    Guid Id,
    Guid TenantId,
    Guid RoomId,
    Guid LeaseId,
    string RoomCode,
    string Title,
    string Description,
    string Priority,
    string Status,
    DateTime CreatedAt,
    DateTime UpdatedAt,
    DateTime? ResolvedAt);
