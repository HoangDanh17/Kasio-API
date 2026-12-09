#pragma warning disable MA0048
namespace Kasio.Application.Common.ReadModels;

/// <summary>Dòng audit đã khử PII để hiển thị cho Owner/Staff/Admin.</summary>
public sealed record AuditLogReadDocument(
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

public sealed record AuditLogSearchCriteria(
    Guid? TenantId,
    Guid? ActorUserId,
    string? Action,
    string? Search,
    DateTime? From,
    DateTime? To,
    int Page,
    int PageSize);
