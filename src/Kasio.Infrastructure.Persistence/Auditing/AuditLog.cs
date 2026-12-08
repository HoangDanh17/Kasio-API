namespace Kasio.Infrastructure.Persistence.Auditing;

/// <summary>Bản ghi audit bất biến cho một domain event.</summary>
public sealed class AuditLog
{
    public Guid Id { get; private set; }
    public string MessageId { get; private set; } = null!;
    public string EventType { get; private set; } = null!;
    public string? ActorUserId { get; private set; }
    public string Payload { get; private set; } = null!;
    public DateTime RecordedAtUtc { get; private set; }

    private AuditLog() { }

    public AuditLog(
        string messageId,
        string eventType,
        string? actorUserId,
        string payload,
        DateTime recordedAtUtc)
    {
        Id = Guid.NewGuid();
        MessageId = messageId;
        EventType = eventType;
        ActorUserId = actorUserId;
        Payload = payload;
        RecordedAtUtc = recordedAtUtc;
    }
}
