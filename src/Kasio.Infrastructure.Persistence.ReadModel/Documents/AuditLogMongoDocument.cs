namespace Kasio.Infrastructure.Persistence.ReadModel.Documents;

public sealed class AuditLogMongoDocument
{
    public Guid Id { get; set; }
    public string EventType { get; set; } = null!;
    public string EntityType { get; set; } = null!;
    public string? EntityId { get; set; }
    public Guid? TenantId { get; set; }
    public string? TenantName { get; set; }
    public Guid? ActorUserId { get; set; }
    public string? ActorName { get; set; }
    public string? ActorRole { get; set; }
    public string Result { get; set; } = null!;
    public DateTime RecordedAtUtc { get; set; }
}
