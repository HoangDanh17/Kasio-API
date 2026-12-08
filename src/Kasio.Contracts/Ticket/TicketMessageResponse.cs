namespace Kasio.Contracts.Ticket;

public sealed record TicketMessageResponse(
    Guid Id,
    Guid TicketId,
    Guid SenderUserId,
    string SenderName,
    string Body,
    bool FromRenter,
    DateTime CreatedAt);
