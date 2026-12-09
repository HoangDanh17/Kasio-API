namespace Kasio.Contracts.Audit;

public sealed record AuditLogResponse(
    Guid Id,
    string EventType,
    string EntityType,
    string? EntityId,
    Guid? TenantId,
    string? TenantName,
    Guid? ActorUserId,
    string? ActorName,
    string? ActorRole,
    string Result,
    DateTime RecordedAtUtc);
