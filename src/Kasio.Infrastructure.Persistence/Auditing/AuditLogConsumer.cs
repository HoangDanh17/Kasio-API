using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using DotNetCore.CAP;
using Kasio.Domain.ConditionReports.Events;
using Kasio.Domain.Invoices.Events;
using Kasio.Domain.Leases.Events;
using Kasio.Domain.Listings.Events;
using Kasio.Domain.MeterReadings.Events;
using Kasio.Domain.Properties.Events;
using Kasio.Domain.Roles.Events;
using Kasio.Domain.Rooms.Events;
using Kasio.Domain.Tenants.Events;
using Kasio.Domain.Users.Events;
using Kasio.Infrastructure.Persistence.ReadModelSync;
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
    AuditLogProjector auditLogProjector,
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

    [CapSubscribe(LeaseEventTypes.EndingSoon)]
    public Task HandleLeaseEndingSoon(JsonElement content, [FromCap] CapHeader header) =>
        WriteAsync(LeaseEventTypes.EndingSoon, content, header);

    [CapSubscribe(LeaseEventTypes.HandoverRecorded)]
    public Task HandleLeaseHandoverRecorded(JsonElement content, [FromCap] CapHeader header) =>
        WriteAsync(LeaseEventTypes.HandoverRecorded, content, header);

    [CapSubscribe(ConditionReportEventTypes.Created)]
    public Task HandleConditionReportCreated(JsonElement content, [FromCap] CapHeader header) =>
        WriteAsync(ConditionReportEventTypes.Created, content, header);

    [CapSubscribe(ConditionReportEventTypes.Updated)]
    public Task HandleConditionReportUpdated(JsonElement content, [FromCap] CapHeader header) =>
        WriteAsync(ConditionReportEventTypes.Updated, content, header);

    [CapSubscribe(ConditionReportEventTypes.Submitted)]
    public Task HandleConditionReportSubmitted(JsonElement content, [FromCap] CapHeader header) =>
        WriteAsync(ConditionReportEventTypes.Submitted, content, header);

    [CapSubscribe(ConditionReportEventTypes.RenterConfirmed)]
    public Task HandleConditionReportConfirmed(JsonElement content, [FromCap] CapHeader header) =>
        WriteAsync(ConditionReportEventTypes.RenterConfirmed, content, header);

    [CapSubscribe(ConditionReportEventTypes.RenterDisputed)]
    public Task HandleConditionReportDisputed(JsonElement content, [FromCap] CapHeader header) =>
        WriteAsync(ConditionReportEventTypes.RenterDisputed, content, header);

    [CapSubscribe(ConditionReportEventTypes.Locked)]
    public Task HandleConditionReportLocked(JsonElement content, [FromCap] CapHeader header) =>
        WriteAsync(ConditionReportEventTypes.Locked, content, header);

    [CapSubscribe(InvoiceEventTypes.Created)]
    public Task HandleInvoiceCreated(JsonElement content, [FromCap] CapHeader header) =>
        WriteAsync(InvoiceEventTypes.Created, content, header);

    [CapSubscribe(InvoiceEventTypes.RenterConfirmed)]
    public Task HandleInvoiceRenterConfirmed(JsonElement content, [FromCap] CapHeader header) =>
        WriteAsync(InvoiceEventTypes.RenterConfirmed, content, header);

    [CapSubscribe(InvoiceEventTypes.RenterDisputed)]
    public Task HandleInvoiceRenterDisputed(JsonElement content, [FromCap] CapHeader header) =>
        WriteAsync(InvoiceEventTypes.RenterDisputed, content, header);

    [CapSubscribe(InvoiceEventTypes.DisputeResponded)]
    public Task HandleInvoiceDisputeResponded(JsonElement content, [FromCap] CapHeader header) =>
        WriteAsync(InvoiceEventTypes.DisputeResponded, content, header);

    [CapSubscribe(InvoiceEventTypes.DueDateExtended)]
    public Task HandleInvoiceDueDateExtended(JsonElement content, [FromCap] CapHeader header) =>
        WriteAsync(InvoiceEventTypes.DueDateExtended, content, header);

    [CapSubscribe(InvoiceEventTypes.PaymentSubmitted)]
    public Task HandleInvoicePaymentSubmitted(JsonElement content, [FromCap] CapHeader header) =>
        WriteAsync(InvoiceEventTypes.PaymentSubmitted, content, header);

    [CapSubscribe(InvoiceEventTypes.PaymentConfirmed)]
    public Task HandleInvoicePaymentConfirmed(JsonElement content, [FromCap] CapHeader header) =>
        WriteAsync(InvoiceEventTypes.PaymentConfirmed, content, header);

    [CapSubscribe(InvoiceEventTypes.MarkedOverdue)]
    public Task HandleInvoiceMarkedOverdue(JsonElement content, [FromCap] CapHeader header) =>
        WriteAsync(InvoiceEventTypes.MarkedOverdue, content, header);

    [CapSubscribe(InvoiceEventTypes.Voided)]
    public Task HandleInvoiceVoided(JsonElement content, [FromCap] CapHeader header) =>
        WriteAsync(InvoiceEventTypes.Voided, content, header);

    [CapSubscribe(InvoiceEventTypes.UnconfirmedIssued)]
    public Task HandleInvoiceUnconfirmedIssued(JsonElement content, [FromCap] CapHeader header) =>
        WriteAsync(InvoiceEventTypes.UnconfirmedIssued, content, header);

    [CapSubscribe(MeterReadingEventTypes.Created)]
    public Task HandleMeterReadingCreated(JsonElement content, [FromCap] CapHeader header) =>
        WriteAsync(MeterReadingEventTypes.Created, content, header);

    [CapSubscribe(MeterReadingEventTypes.Updated)]
    public Task HandleMeterReadingUpdated(JsonElement content, [FromCap] CapHeader header) =>
        WriteAsync(MeterReadingEventTypes.Updated, content, header);

    [CapSubscribe(MeterReadingEventTypes.Submitted)]
    public Task HandleMeterReadingSubmitted(JsonElement content, [FromCap] CapHeader header) =>
        WriteAsync(MeterReadingEventTypes.Submitted, content, header);

    [CapSubscribe(MeterReadingEventTypes.Confirmed)]
    public Task HandleMeterReadingConfirmed(JsonElement content, [FromCap] CapHeader header) =>
        WriteAsync(MeterReadingEventTypes.Confirmed, content, header);

    [CapSubscribe(MeterReadingEventTypes.Disputed)]
    public Task HandleMeterReadingDisputed(JsonElement content, [FromCap] CapHeader header) =>
        WriteAsync(MeterReadingEventTypes.Disputed, content, header);

    [CapSubscribe(MeterReadingEventTypes.DisputeResponded)]
    public Task HandleMeterReadingDisputeResponded(JsonElement content, [FromCap] CapHeader header) =>
        WriteAsync(MeterReadingEventTypes.DisputeResponded, content, header);

    [CapSubscribe(ListingEventTypes.Created)]
    public Task HandleListingCreated(JsonElement content, [FromCap] CapHeader header) =>
        WriteAsync(ListingEventTypes.Created, content, header);

    [CapSubscribe(ListingEventTypes.Updated)]
    public Task HandleListingUpdated(JsonElement content, [FromCap] CapHeader header) =>
        WriteAsync(ListingEventTypes.Updated, content, header);

    [CapSubscribe(ListingEventTypes.Approved)]
    public Task HandleListingApproved(JsonElement content, [FromCap] CapHeader header) =>
        WriteAsync(ListingEventTypes.Approved, content, header);

    [CapSubscribe(ListingEventTypes.Rejected)]
    public Task HandleListingRejected(JsonElement content, [FromCap] CapHeader header) =>
        WriteAsync(ListingEventTypes.Rejected, content, header);

    [CapSubscribe(ListingEventTypes.Closed)]
    public Task HandleListingClosed(JsonElement content, [FromCap] CapHeader header) =>
        WriteAsync(ListingEventTypes.Closed, content, header);

    [CapSubscribe(ViewingRequestEventTypes.Created)]
    public Task HandleViewingRequestCreated(JsonElement content, [FromCap] CapHeader header) =>
        WriteAsync(ViewingRequestEventTypes.Created, content, header);

    [CapSubscribe(ViewingRequestEventTypes.StatusChanged)]
    public Task HandleViewingRequestStatusChanged(JsonElement content, [FromCap] CapHeader header) =>
        WriteAsync(ViewingRequestEventTypes.StatusChanged, content, header);

    private async Task WriteAsync(string eventType, JsonElement content, CapHeader header)
    {
        var payload = content.GetRawText();
        var messageId = GetHeader(header, MessageIdHeader) ?? Hash(eventType, payload);

        // CAP là at-least-once: chống ghi trùng khi message được retry; nhưng vẫn phải
        // đảm bảo projection Mongo đã có, phòng trường hợp lần trước ghi PG xong rồi lỗi Mongo.
        var existing = await dbContext.AuditLogs
            .AsNoTracking()
            .FirstOrDefaultAsync(log => log.MessageId == messageId)
            .ConfigureAwait(false);

        if (existing is not null)
        {
            await auditLogProjector.ProjectAsync(existing).ConfigureAwait(false);
            return;
        }

        var actorUserId = GetHeader(header, ActorHeader) ?? GetActorFromContent(content);

        var log = new AuditLog(
            messageId,
            eventType,
            actorUserId,
            payload,
            DateTime.UtcNow);

        dbContext.AuditLogs.Add(log);

        try
        {
            await dbContext.SaveChangesAsync().ConfigureAwait(false);
            await auditLogProjector.ProjectAsync(log).ConfigureAwait(false);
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
