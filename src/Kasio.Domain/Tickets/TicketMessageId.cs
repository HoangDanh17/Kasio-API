namespace Kasio.Domain.Tickets;

public readonly record struct TicketMessageId(Guid Value)
{
    public static TicketMessageId New() => new(Guid.NewGuid());
}
