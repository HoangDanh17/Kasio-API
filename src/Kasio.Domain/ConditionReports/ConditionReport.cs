using ErrorOr;
using Kasio.Domain.Common;
using Kasio.Domain.ConditionReports.Events;
using Kasio.Domain.Leases;
using Kasio.Domain.Rooms;
using Kasio.Domain.Tenants;
using Kasio.Domain.Users;

namespace Kasio.Domain.ConditionReports;

/// <summary>
/// Biên bản hiện trạng check-in/check-out. Không xử lý khấu trừ/hoàn cọc;
/// phần tiền được hai bên thực hiện trực tiếp ngoài hệ thống.
/// </summary>
public sealed class ConditionReport : AggregateRoot<ConditionReportId>
{
    public static readonly IReadOnlyList<string> DefaultAreas =
    [
        "Tường",
        "Sàn",
        "Cửa",
        "Nhà vệ sinh",
        "Nhà bếp",
        "Ban công",
        "Thiết bị",
        "Đồ đạc",
        "Khác"
    ];

    public TenantId TenantId { get; private set; }
    public LeaseId LeaseId { get; private set; }
    public RoomId RoomId { get; private set; }
    public ConditionReportType Type { get; private set; }
    public ConditionReportStatus Status { get; private set; } = ConditionReportStatus.Draft;
    public string? Note { get; private set; }
    public UserId CreatedByUserId { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime UpdatedAt { get; private set; }
    public DateTime? SubmittedAt { get; private set; }
    public DateTime? DisputedAt { get; private set; }
    public DateTime? LockedAt { get; private set; }
    public string? RenterDisputeReason { get; private set; }
    public bool UnconfirmedCheckout { get; private set; }

    private readonly List<ConditionReportItem> _items = [];
    public IReadOnlyList<ConditionReportItem> Items => _items;

    private ConditionReport() { }

    private ConditionReport(
        ConditionReportId id,
        TenantId tenantId,
        LeaseId leaseId,
        RoomId roomId,
        ConditionReportType type,
        string? note,
        UserId createdByUserId,
        DateTime createdAt)
    {
        Id = id;
        TenantId = tenantId;
        LeaseId = leaseId;
        RoomId = roomId;
        Type = type;
        Note = NormalizeOptional(note);
        CreatedByUserId = createdByUserId;
        CreatedAt = createdAt;
        UpdatedAt = createdAt;
    }

    public static ErrorOr<ConditionReport> Create(
        TenantId tenantId,
        LeaseId leaseId,
        RoomId roomId,
        ConditionReportType type,
        string? note,
        UserId createdByUserId,
        IEnumerable<ConditionItemInput>? items = null)
    {
        if (tenantId.Value == Guid.Empty)
            return ConditionReportErrors.InvalidTenant;

        if (leaseId.Value == Guid.Empty)
            return ConditionReportErrors.InvalidLease;

        if (roomId.Value == Guid.Empty)
            return ConditionReportErrors.InvalidRoom;

        if (createdByUserId.Value == Guid.Empty)
            return ConditionReportErrors.InvalidActor;

        var inputs = items?.ToList();

        if (inputs is null || inputs.Count == 0)
            inputs = DefaultAreas
                .Select(area => new ConditionItemInput(area, ConditionLevel.Good, null, []))
                .ToList();

        var validation = ValidateItems(note, inputs);

        if (validation.IsError)
            return validation.Errors;

        var now = DateTime.UtcNow;
        var report = new ConditionReport(
            ConditionReportId.New(),
            tenantId,
            leaseId,
            roomId,
            type,
            note,
            createdByUserId,
            now);

        report.ReplaceItems(inputs, createdByUserId, now);
        report.RaiseDomainEvent(new ConditionReportCreatedDomainEvent(
            report.Id, tenantId, leaseId, type, now));

        return report;
    }

    public ErrorOr<Success> Update(
        string? note,
        IEnumerable<ConditionItemInput> items,
        UserId actorUserId)
    {
        if (Status is not (ConditionReportStatus.Draft or ConditionReportStatus.Disputed))
            return ConditionReportErrors.Locked;

        var inputs = items.ToList();
        var validation = ValidateItems(note, inputs);

        if (validation.IsError)
            return validation.Errors;

        var now = DateTime.UtcNow;

        Note = NormalizeOptional(note);
        ReplaceItems(inputs, actorUserId, now);
        UpdatedAt = now;

        RaiseDomainEvent(new ConditionReportUpdatedDomainEvent(
            Id, TenantId, LeaseId, Type, now));

        return Result.Success;
    }

    public ErrorOr<Success> Submit(UserId actorUserId)
    {
        if (Status is not (ConditionReportStatus.Draft or ConditionReportStatus.Disputed))
            return ConditionReportErrors.InvalidStatusTransition;

        var now = DateTime.UtcNow;
        Status = ConditionReportStatus.PendingRenter;
        SubmittedAt = now;
        UpdatedAt = now;

        RaiseDomainEvent(new ConditionReportSubmittedDomainEvent(
            Id, TenantId, LeaseId, Type, now));

        return Result.Success;
    }

    public ErrorOr<Success> ConfirmByRenter()
    {
        if (Status != ConditionReportStatus.PendingRenter)
            return ConditionReportErrors.InvalidStatusTransition;

        var now = DateTime.UtcNow;
        Status = ConditionReportStatus.Locked;
        LockedAt = now;
        UpdatedAt = now;

        RaiseDomainEvent(new ConditionReportRenterConfirmedDomainEvent(
            Id, TenantId, LeaseId, Type, now));

        return Result.Success;
    }

    public ErrorOr<Success> Dispute(string? reason)
    {
        if (Status != ConditionReportStatus.PendingRenter)
            return ConditionReportErrors.InvalidStatusTransition;

        if (reason is { Length: > 1000 })
            return ConditionReportErrors.NoteTooLong;

        var now = DateTime.UtcNow;
        Status = ConditionReportStatus.Disputed;
        DisputedAt = now;
        RenterDisputeReason = NormalizeOptional(reason);
        UpdatedAt = now;

        RaiseDomainEvent(new ConditionReportRenterDisputedDomainEvent(
            Id, TenantId, LeaseId, Type, RenterDisputeReason, now));

        return Result.Success;
    }

    /// <summary>Check-out quá 72 giờ không phản hồi: Owner được chốt với cờ unconfirmed.</summary>
    public ErrorOr<Success> ForceLockCheckout(DateTime utcNow)
    {
        if (Type != ConditionReportType.CheckOut)
            return ConditionReportErrors.InvalidStatusTransition;

        if (Status != ConditionReportStatus.PendingRenter)
            return ConditionReportErrors.InvalidStatusTransition;

        if (SubmittedAt is null || utcNow < SubmittedAt.Value.AddHours(72))
            return ConditionReportErrors.NotDueForForceLock;

        Status = ConditionReportStatus.Locked;
        LockedAt = utcNow;
        UnconfirmedCheckout = true;
        UpdatedAt = utcNow;

        RaiseDomainEvent(new ConditionReportLockedDomainEvent(
            Id, TenantId, LeaseId, Type, UnconfirmedCheckout, utcNow));

        return Result.Success;
    }

    private void ReplaceItems(
        IReadOnlyList<ConditionItemInput> inputs,
        UserId actorUserId,
        DateTime utcNow)
    {
        _items.Clear();

        for (var index = 0; index < inputs.Count; index++)
        {
            var input = inputs[index];
            _items.Add(ConditionReportItem.Create(
                input.Area,
                input.Condition,
                input.Note,
                index,
                input.PhotoUrls,
                actorUserId,
                utcNow));
        }
    }

    private static ErrorOr<Success> ValidateItems(
        string? note,
        IReadOnlyList<ConditionItemInput> items)
    {
        if (note is { Length: > 2000 })
            return ConditionReportErrors.NoteTooLong;

        if (items.Count is < 1 or > 50)
            return ConditionReportErrors.InvalidItemCount;

        foreach (var item in items)
        {
            if (string.IsNullOrWhiteSpace(item.Area) || item.Area.Trim().Length > 100)
                return ConditionReportErrors.InvalidArea;

            if (item.Note is { Length: > 1000 })
                return ConditionReportErrors.ItemNoteTooLong;

            if (item.PhotoUrls.Count > 10)
                return ConditionReportErrors.TooManyPhotos;

            if (item.PhotoUrls.Any(url => string.IsNullOrWhiteSpace(url) || url.Length > 500))
                return ConditionReportErrors.InvalidPhoto;
        }

        return Result.Success;
    }

    private static string? NormalizeOptional(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
