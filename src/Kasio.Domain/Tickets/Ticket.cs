using ErrorOr;
using Kasio.Domain.Common;
using Kasio.Domain.Leases;
using Kasio.Domain.Rooms;
using Kasio.Domain.Tenants;
using Kasio.Domain.Users;

namespace Kasio.Domain.Tickets;

/// <summary>Phiếu báo hư hỏng/sự cố của người thuê cho một phòng.</summary>
public sealed class Ticket : AggregateRoot<TicketId>
{
    public TenantId TenantId { get; private set; }
    public RoomId RoomId { get; private set; }
    public LeaseId LeaseId { get; private set; }
    public UserId RequesterUserId { get; private set; }
    public string RoomCode { get; private set; } = null!;
    public string Title { get; private set; } = null!;
    public string Description { get; private set; } = null!;
    public TicketPriority Priority { get; private set; }
    public TicketStatus Status { get; private set; } = TicketStatus.Open;
    public DateTime CreatedAt { get; private set; }
    public DateTime UpdatedAt { get; private set; }
    public DateTime? ResolvedAt { get; private set; }

    private Ticket() { }

    private Ticket(
        TicketId id,
        TenantId tenantId,
        RoomId roomId,
        LeaseId leaseId,
        UserId requesterUserId,
        string roomCode,
        string title,
        string description,
        TicketPriority priority,
        DateTime createdAt)
    {
        Id = id;
        TenantId = tenantId;
        RoomId = roomId;
        LeaseId = leaseId;
        RequesterUserId = requesterUserId;
        RoomCode = roomCode;
        Title = title;
        Description = description;
        Priority = priority;
        Status = TicketStatus.Open;
        CreatedAt = createdAt;
        UpdatedAt = createdAt;
    }

    public static ErrorOr<Ticket> Create(
        TenantId tenantId,
        RoomId roomId,
        LeaseId leaseId,
        UserId requesterUserId,
        string roomCode,
        string title,
        string description,
        TicketPriority priority)
    {
        if (tenantId.Value == Guid.Empty)
            return TicketErrors.InvalidTenant;

        if (roomId.Value == Guid.Empty)
            return TicketErrors.InvalidRoom;

        if (requesterUserId.Value == Guid.Empty)
            return TicketErrors.InvalidRequester;

        if (string.IsNullOrWhiteSpace(title) || title.Trim().Length > 200)
            return TicketErrors.InvalidTitle;

        if (string.IsNullOrWhiteSpace(description) || description.Trim().Length > 4000)
            return TicketErrors.InvalidDescription;

        var now = DateTime.UtcNow;

        return new Ticket(
            TicketId.New(),
            tenantId,
            roomId,
            leaseId,
            requesterUserId,
            roomCode.Trim(),
            title.Trim(),
            description.Trim(),
            priority,
            now);
    }

    public ErrorOr<Success> ChangeStatus(TicketStatus status)
    {
        if (status == Status)
            return Result.Success;

        var allowed = (Status, status) switch
        {
            (TicketStatus.Open, TicketStatus.InProgress) => true,
            (TicketStatus.Open, TicketStatus.Resolved) => true,
            (TicketStatus.Open, TicketStatus.Closed) => true,
            (TicketStatus.InProgress, TicketStatus.Resolved) => true,
            (TicketStatus.InProgress, TicketStatus.Closed) => true,
            (TicketStatus.Resolved, TicketStatus.InProgress) => true,
            (TicketStatus.Resolved, TicketStatus.Closed) => true,
            _ => false
        };

        if (!allowed)
            return TicketErrors.InvalidStatusTransition;

        Status = status;
        ResolvedAt = status == TicketStatus.Resolved ? DateTime.UtcNow : ResolvedAt;
        UpdatedAt = DateTime.UtcNow;

        return Result.Success;
    }
}
