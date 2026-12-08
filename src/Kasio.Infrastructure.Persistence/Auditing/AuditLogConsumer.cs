using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using DotNetCore.CAP;
using Kasio.Domain.Leases.Events;
using Kasio.Domain.Properties.Events;
using Kasio.Domain.Roles.Events;
using Kasio.Domain.Rooms.Events;
using Kasio.Domain.Tenants.Events;
using Kasio.Domain.Users.Events;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Npgsql;

namespace Kasio.Infrastructure.Persistence.Auditing;

/// <summary>
/// CAP subscriber ghi các domain event nhạy cảm vào bảng audit.
/// Message id + actor được UnitOfWork gắn vào header khi publish.
/// </summary>
public sealed class AuditLogConsumer(
    KasioDbContext dbContext,
    ILogger<AuditLogConsumer> logger) : ICapSubscribe
{
    private const string ActorHeader = "actor_user_id";
    private const string MessageIdHeader = "audit_message_id";

    [CapSubscribe(UserEventTypes.UserCreated)]
    public Task HandleUserCreated(JsonElement content, [FromCap] CapHeader header) =>
        WriteAsync(UserEventTypes.UserCreated, content, header);

    [CapSubscribe(UserEventTypes.UserDeactivated)]
    public Task HandleUserDeactivated(JsonElement content, [FromCap] CapHeader header) =>
        WriteAsync(UserEventTypes.UserDeactivated, content, header);

    [CapSubscribe(UserEventTypes.UserTenantAssigned)]
    public Task HandleUserTenantAssigned(JsonElement content, [FromCap] CapHeader header) =>
        WriteAsync(UserEventTypes.UserTenantAssigned, content, header);

    [CapSubscribe(UserEventTypes.AssignRoleUser)]
    public Task HandleUserRoleAssigned(JsonElement content, [FromCap] CapHeader header) =>
        WriteAsync(UserEventTypes.AssignRoleUser, content, header);

    [CapSubscribe(UserEventTypes.UserPermissionGranted)]
    public Task HandleUserPermissionGranted(JsonElement content, [FromCap] CapHeader header) =>
        WriteAsync(UserEventTypes.UserPermissionGranted, content, header);

    [CapSubscribe(UserEventTypes.UserPermissionDenied)]
    public Task HandleUserPermissionDenied(JsonElement content, [FromCap] CapHeader header) =>
        WriteAsync(UserEventTypes.UserPermissionDenied, content, header);

    [CapSubscribe(UserEventTypes.UserPermissionRemoved)]
    public Task HandleUserPermissionRemoved(JsonElement content, [FromCap] CapHeader header) =>
        WriteAsync(UserEventTypes.UserPermissionRemoved, content, header);

    [CapSubscribe(RoleEventTypes.RoleCreated)]
    public Task HandleRoleCreated(JsonElement content, [FromCap] CapHeader header) =>
        WriteAsync(RoleEventTypes.RoleCreated, content, header);

    [CapSubscribe(RoleEventTypes.RoleUpdated)]
    public Task HandleRoleUpdated(JsonElement content, [FromCap] CapHeader header) =>
        WriteAsync(RoleEventTypes.RoleUpdated, content, header);

    [CapSubscribe(RoleEventTypes.RoleDeleted)]
    public Task HandleRoleDeleted(JsonElement content, [FromCap] CapHeader header) =>
        WriteAsync(RoleEventTypes.RoleDeleted, content, header);

    [CapSubscribe(RoleEventTypes.RolePermissionGranted)]
    public Task HandleRolePermissionGranted(JsonElement content, [FromCap] CapHeader header) =>
        WriteAsync(RoleEventTypes.RolePermissionGranted, content, header);

    [CapSubscribe(RoleEventTypes.RolePermissionRemoved)]
    public Task HandleRolePermissionRemoved(JsonElement content, [FromCap] CapHeader header) =>
        WriteAsync(RoleEventTypes.RolePermissionRemoved, content, header);

    [CapSubscribe(TenantEventTypes.TenantCreated)]
    public Task HandleTenantCreated(JsonElement content, [FromCap] CapHeader header) =>
        WriteAsync(TenantEventTypes.TenantCreated, content, header);

    [CapSubscribe(TenantEventTypes.TenantOwnerAssigned)]
    public Task HandleTenantOwnerAssigned(JsonElement content, [FromCap] CapHeader header) =>
        WriteAsync(TenantEventTypes.TenantOwnerAssigned, content, header);

    [CapSubscribe(PropertyEventTypes.PropertyCreated)]
    public Task HandlePropertyCreated(JsonElement content, [FromCap] CapHeader header) =>
        WriteAsync(PropertyEventTypes.PropertyCreated, content, header);

    [CapSubscribe(PropertyEventTypes.PropertyUpdated)]
    public Task HandlePropertyUpdated(JsonElement content, [FromCap] CapHeader header) =>
        WriteAsync(PropertyEventTypes.PropertyUpdated, content, header);

    [CapSubscribe(PropertyEventTypes.PropertyArchived)]
    public Task HandlePropertyArchived(JsonElement content, [FromCap] CapHeader header) =>
        WriteAsync(PropertyEventTypes.PropertyArchived, content, header);

    [CapSubscribe(TenantEventTypes.TenantStatusChanged)]
    public Task HandleTenantStatusChanged(JsonElement content, [FromCap] CapHeader header) =>
        WriteAsync(TenantEventTypes.TenantStatusChanged, content, header);

    [CapSubscribe(TenantEventTypes.TenantAutoApproveChanged)]
    public Task HandleTenantAutoApproveChanged(JsonElement content, [FromCap] CapHeader header) =>
        WriteAsync(TenantEventTypes.TenantAutoApproveChanged, content, header);

    [CapSubscribe(RoomEventTypes.RoomCreated)]
    public Task HandleRoomCreated(JsonElement content, [FromCap] CapHeader header) =>
        WriteAsync(RoomEventTypes.RoomCreated, content, header);

    [CapSubscribe(RoomEventTypes.RoomUpdated)]
    public Task HandleRoomUpdated(JsonElement content, [FromCap] CapHeader header) =>
        WriteAsync(RoomEventTypes.RoomUpdated, content, header);

    [CapSubscribe(RoomEventTypes.RoomStatusChanged)]
    public Task HandleRoomStatusChanged(JsonElement content, [FromCap] CapHeader header) =>
        WriteAsync(RoomEventTypes.RoomStatusChanged, content, header);

    [CapSubscribe(LeaseTemplateEventTypes.Created)]
    public Task HandleLeaseTemplateCreated(JsonElement content, [FromCap] CapHeader header) =>
        WriteAsync(LeaseTemplateEventTypes.Created, content, header);

    [CapSubscribe(LeaseTemplateEventTypes.Published)]
    public Task HandleLeaseTemplatePublished(JsonElement content, [FromCap] CapHeader header) =>
        WriteAsync(LeaseTemplateEventTypes.Published, content, header);

    [CapSubscribe(LeaseTemplateEventTypes.Archived)]
    public Task HandleLeaseTemplateArchived(JsonElement content, [FromCap] CapHeader header) =>
        WriteAsync(LeaseTemplateEventTypes.Archived, content, header);

    [CapSubscribe(LeaseEventTypes.Created)]
    public Task HandleLeaseCreated(JsonElement content, [FromCap] CapHeader header) =>
        WriteAsync(LeaseEventTypes.Created, content, header);

    [CapSubscribe(LeaseEventTypes.Activated)]
    public Task HandleLeaseActivated(JsonElement content, [FromCap] CapHeader header) =>
        WriteAsync(LeaseEventTypes.Activated, content, header);

    [CapSubscribe(LeaseEventTypes.Cancelled)]
    public Task HandleLeaseCancelled(JsonElement content, [FromCap] CapHeader header) =>
        WriteAsync(LeaseEventTypes.Cancelled, content, header);

    [CapSubscribe(LeaseEventTypes.Renewed)]
    public Task HandleLeaseRenewed(JsonElement content, [FromCap] CapHeader header) =>
        WriteAsync(LeaseEventTypes.Renewed, content, header);

    [CapSubscribe(LeaseEventTypes.Terminated)]
    public Task HandleLeaseTerminated(JsonElement content, [FromCap] CapHeader header) =>
        WriteAsync(LeaseEventTypes.Terminated, content, header);

    private async Task WriteAsync(string eventType, JsonElement content, CapHeader header)
    {
        var payload = content.GetRawText();
        var messageId = GetHeader(header, MessageIdHeader) ?? Hash(eventType, payload);

        // CAP là at-least-once: chống ghi trùng khi message được retry.
        if (await dbContext.AuditLogs.AnyAsync(log => log.MessageId == messageId).ConfigureAwait(false))
            return;

        var actorUserId = GetHeader(header, ActorHeader) ?? GetActorFromContent(content);

        dbContext.AuditLogs.Add(new AuditLog(
            messageId,
            eventType,
            actorUserId,
            payload,
            DateTime.UtcNow));

        try
        {
            await dbContext.SaveChangesAsync().ConfigureAwait(false);
        }
        catch (DbUpdateException exception) when (IsUniqueViolation(exception))
        {
            // Unique index bảo vệ trường hợp hai consumer cùng ghi một message.
            logger.LogWarning(exception, "Bỏ qua audit trùng cho message {MessageId}.", messageId);
        }
    }

    private static bool IsUniqueViolation(DbUpdateException exception) =>
        exception.InnerException is PostgresException
        {
            SqlState: PostgresErrorCodes.UniqueViolation
        };

    private static string? GetHeader(CapHeader header, string key) =>
        header.TryGetValue(key, out var value) && !string.IsNullOrWhiteSpace(value) ? value : null;

    private static string? GetActorFromContent(JsonElement content)
    {
        if (content.ValueKind != JsonValueKind.Object)
            return null;

        foreach (var propertyName in new[] { "ActorUserId", "RepresentativeUserId" })
        {
            if (content.TryGetProperty(propertyName, out var value)
                && value.ValueKind == JsonValueKind.String)
                return value.GetString();
        }

        return null;
    }

    private static string Hash(string eventType, string payload)
    {
        var bytes = Encoding.UTF8.GetBytes(eventType + "|" + payload);
        return Convert.ToHexString(SHA256.HashData(bytes));
    }
}
