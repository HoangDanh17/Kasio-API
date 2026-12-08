using ErrorOr;
using Kasio.Domain.Common;
using Kasio.Domain.Tenants;
using Kasio.Domain.Users;

namespace Kasio.Domain.Tickets;

public sealed class TicketMessage : AggregateRoot<TicketMessageId>
{
    public TenantId TenantId { get; private set; }
    public TicketId TicketId { get; private set; }
    public UserId SenderUserId { get; private set; }
    public string Body { get; private set; } = null!;
    public DateTime CreatedAt { get; private set; }

    private TicketMessage() { }

    private TicketMessage(
        TicketMessageId id,
        TenantId tenantId,
        TicketId ticketId,
        UserId senderUserId,
        string body,
        DateTime createdAt)
    {
        Id = id;
        TenantId = tenantId;
        TicketId = ticketId;
        SenderUserId = senderUserId;
        Body = body;
        CreatedAt = createdAt;
    }

    public static ErrorOr<TicketMessage> Create(
        TenantId tenantId,
        TicketId ticketId,
        UserId senderUserId,
        string body)
    {
        if (tenantId.Value == Guid.Empty)
            return TicketErrors.InvalidTenant;

        if (ticketId.Value == Guid.Empty)
            return TicketErrors.NotFound;

        if (senderUserId.Value == Guid.Empty)
            return TicketErrors.InvalidRequester;

        if (string.IsNullOrWhiteSpace(body) || body.Trim().Length > 2000)
            return TicketErrors.InvalidDescription;

        return new TicketMessage(
            TicketMessageId.New(),
            tenantId,
            ticketId,
            senderUserId,
            body.Trim(),
            DateTime.UtcNow);
    }
}
