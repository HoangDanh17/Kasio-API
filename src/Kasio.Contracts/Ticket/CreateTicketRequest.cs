namespace Kasio.Contracts.Ticket;

public sealed record CreateTicketRequest(
    Guid LeaseId,
    string Title,
    string Description,
    string Priority = "Normal");
