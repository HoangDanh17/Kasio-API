using Kasio.Application.Common.ReadModels;
using Kasio.Infrastructure.Persistence.ReadModel.Documents;

namespace Kasio.Infrastructure.Persistence.ReadModel.Mapping;

internal static class AuditLogDocumentMapping
{
    public static AuditLogMongoDocument ToDocument(AuditLogReadDocument source) => new()
    {
        Id = source.Id,
        EventType = source.EventType,
        EntityType = source.EntityType,
        EntityId = source.EntityId,
        TenantId = source.TenantId,
        TenantName = source.TenantName,
        ActorUserId = source.ActorUserId,
        ActorName = source.ActorName,
        ActorRole = source.ActorRole,
        Result = source.Result,
        RecordedAtUtc = source.RecordedAtUtc,
    };

    public static AuditLogReadDocument ToReadDocument(AuditLogMongoDocument source) => new(
        source.Id,
        source.EventType,
        source.EntityType,
        source.EntityId,
        source.TenantId,
        source.TenantName,
        source.ActorUserId,
        source.ActorName,
        source.ActorRole,
        source.Result,
        source.RecordedAtUtc);
}
