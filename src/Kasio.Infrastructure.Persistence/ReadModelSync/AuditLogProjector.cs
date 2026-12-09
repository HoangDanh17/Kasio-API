#pragma warning disable MA0051
using System.Text.Json;
using Kasio.Application.Common.Interfaces;
using Kasio.Application.Common.ReadModels;
using Kasio.Infrastructure.Persistence.Auditing;
using Kasio.Domain.Tenants;
using Kasio.Domain.Users;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Kasio.Infrastructure.Persistence.ReadModelSync;

/// <summary>
/// Chiếu audit PostgreSQL sang Mongo và khử PII: chỉ giữ actor/role, tenant,
/// action, entity, thời gian, kết quả; không đưa payload gốc lên read model.
/// </summary>
public sealed class AuditLogProjector(
    KasioDbContext dbContext,
    IAuditLogReadModel readModel,
    ILogger<AuditLogProjector> logger)
{
    public async Task ProjectAsync(AuditLog log, CancellationToken cancellationToken = default)
    {
        var document = await BuildAsync(log, cancellationToken);
        await readModel.UpsertAsync(document, cancellationToken);
    }

    public async Task RebuildAllAsync(CancellationToken cancellationToken = default)
    {
        var logs = await dbContext.AuditLogs
            .AsNoTracking()
            .OrderBy(log => log.RecordedAtUtc)
            .ToListAsync(cancellationToken);

        foreach (var log in logs)
            await ProjectAsync(log, cancellationToken);

        logger.LogInformation("Đã chiếu {Count} audit log sang Mongo.", logs.Count);
    }

    private async Task<AuditLogReadDocument> BuildAsync(
        AuditLog log, CancellationToken cancellationToken)
    {
        JsonElement root = default;

        try
        {
            using var parsed = JsonDocument.Parse(log.Payload);
            root = parsed.RootElement.Clone();
        }
        catch (JsonException exception)
        {
            logger.LogWarning(exception, "Audit log {AuditId} có payload không phải JSON.", log.Id);
        }

        var actorId = Guid.TryParse(log.ActorUserId, out var parsedActorId)
            ? parsedActorId
            : (Guid?)null;

        var actor = actorId is { } value
            ? await dbContext.Users.AsNoTracking()
                .FirstOrDefaultAsync(user => user.Id == new UserId(value), cancellationToken)
            : null;

        var role = actor is null
            ? null
            : await dbContext.Roles.AsNoTracking()
                .FirstOrDefaultAsync(item => item.Id == actor.RoleId, cancellationToken);

        var tenantId = ReadGuid(root, "TenantId") ?? actor?.TenantId?.Value;

        var tenant = tenantId is { } tenantValue
            ? await dbContext.Tenants.AsNoTracking()
                .FirstOrDefaultAsync(item => item.Id == new TenantId(tenantValue), cancellationToken)
            : null;

        var entityType = log.EventType.Split('.', 2)[0];
        var entityId = ReadEntityId(root);
        var actorRole = role?.Name;

        return new AuditLogReadDocument(
            log.Id,
            log.EventType,
            entityType,
            entityId,
            tenantId,
            tenant?.Name,
            actorId,
            actor?.FullName,
            actorRole,
            "Success",
            log.RecordedAtUtc);
    }

    private static string? ReadEntityId(JsonElement root)
    {
        if (root.ValueKind != JsonValueKind.Object)
            return null;

        foreach (var name in new[]
                 {
                     "Id", "LeaseId", "InvoiceId", "MeterReadingId", "ListingId",
                     "ViewingRequestId", "TicketId", "ConditionReportId", "PropertyId",
                     "RoomId", "UserId", "RoleId", "TemplateId"
                 })
        {
            var id = ReadGuid(root, name);
            if (id is not null)
                return id.Value.ToString();
        }

        return null;
    }

    private static Guid? ReadGuid(JsonElement root, string propertyName)
    {
        if (root.ValueKind != JsonValueKind.Object
            || !root.TryGetProperty(propertyName, out var value))
            return null;

        if (value.ValueKind == JsonValueKind.String
            && Guid.TryParse(value.GetString(), out var parsed))
            return parsed;

        if (value.ValueKind == JsonValueKind.Object
            && value.TryGetProperty("Value", out var nested)
            && nested.ValueKind == JsonValueKind.String
            && Guid.TryParse(nested.GetString(), out var nestedParsed))
            return nestedParsed;

        return null;
    }
}
