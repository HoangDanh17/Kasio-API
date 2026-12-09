using ErrorOr;
using Kasio.Domain.Common;
using Kasio.Domain.Leases;
using Kasio.Domain.MeterReadings.Events;
using Kasio.Domain.Rooms;
using Kasio.Domain.Tenants;
using Kasio.Domain.Users;

namespace Kasio.Domain.MeterReadings;

/// <summary>
/// Chỉ số điện/nước của một kỳ thuê. Owner nhập và gửi, Renter xác nhận hoặc phản hồi;
/// hóa đơn chỉ được phát hành từ chỉ số đã xác nhận hoặc đã quá 72 giờ.
/// </summary>
public sealed class MeterReading : AggregateRoot<MeterReadingId>
{
    public const int InvoiceGraceHours = 72;

    public TenantId TenantId { get; private set; }
    public LeaseId LeaseId { get; private set; }
    public RoomId RoomId { get; private set; }
    public int PeriodYear { get; private set; }
    public int PeriodMonth { get; private set; }
    public decimal ElectricityPreviousReading { get; private set; }
    public decimal ElectricityCurrentReading { get; private set; }
    public decimal WaterPreviousReading { get; private set; }
    public decimal WaterCurrentReading { get; private set; }
    public long ElectricityUnitPrice { get; private set; }
    public long WaterUnitPrice { get; private set; }
    public string? ElectricityPhotoUrl { get; private set; }
    public string? WaterPhotoUrl { get; private set; }
    public bool MeterReplaced { get; private set; }
    public string? Note { get; private set; }
    public MeterReadingStatus Status { get; private set; } = MeterReadingStatus.Draft;
    public UserId CreatedByUserId { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime UpdatedAt { get; private set; }
    public DateTime? SubmittedAt { get; private set; }
    public DateTime? ConfirmedAt { get; private set; }
    public DateTime? DisputedAt { get; private set; }
    public string? DisputeReason { get; private set; }
    public string? OwnerResponse { get; private set; }
    public DateTime? OwnerRespondedAt { get; private set; }

    public decimal ElectricityUsage => MeterReplaced
        ? ElectricityCurrentReading
        : ElectricityCurrentReading - ElectricityPreviousReading;

    public decimal WaterUsage => MeterReplaced
        ? WaterCurrentReading
        : WaterCurrentReading - WaterPreviousReading;

    private MeterReading() { }

    private MeterReading(
        MeterReadingId id,
        TenantId tenantId,
        LeaseId leaseId,
        RoomId roomId,
        int periodYear,
        int periodMonth,
        decimal electricityPreviousReading,
        decimal electricityCurrentReading,
        decimal waterPreviousReading,
        decimal waterCurrentReading,
        long electricityUnitPrice,
        long waterUnitPrice,
        string? electricityPhotoUrl,
        string? waterPhotoUrl,
        bool meterReplaced,
        string? note,
        UserId createdByUserId,
        DateTime createdAt)
    {
        Id = id;
        TenantId = tenantId;
        LeaseId = leaseId;
        RoomId = roomId;
        PeriodYear = periodYear;
        PeriodMonth = periodMonth;
        ElectricityPreviousReading = electricityPreviousReading;
        ElectricityCurrentReading = electricityCurrentReading;
        WaterPreviousReading = waterPreviousReading;
        WaterCurrentReading = waterCurrentReading;
        ElectricityUnitPrice = electricityUnitPrice;
        WaterUnitPrice = waterUnitPrice;
        ElectricityPhotoUrl = Normalize(electricityPhotoUrl);
        WaterPhotoUrl = Normalize(waterPhotoUrl);
        MeterReplaced = meterReplaced;
        Note = Normalize(note);
        CreatedByUserId = createdByUserId;
        CreatedAt = createdAt;
        UpdatedAt = createdAt;
    }

    public static ErrorOr<MeterReading> Create(
        TenantId tenantId,
        LeaseId leaseId,
        RoomId roomId,
        int periodYear,
        int periodMonth,
        decimal electricityPreviousReading,
        decimal electricityCurrentReading,
        decimal waterPreviousReading,
        decimal waterCurrentReading,
        long electricityUnitPrice,
        long waterUnitPrice,
        string? electricityPhotoUrl,
        string? waterPhotoUrl,
        bool meterReplaced,
        string? note,
        UserId createdByUserId)
    {
        if (tenantId.Value == Guid.Empty)
            return MeterReadingErrors.InvalidTenant;

        if (leaseId.Value == Guid.Empty)
            return MeterReadingErrors.InvalidLease;

        if (roomId.Value == Guid.Empty)
            return MeterReadingErrors.InvalidRoom;

        if (createdByUserId.Value == Guid.Empty)
            return MeterReadingErrors.InvalidTenant;

        var validation = ValidateValues(
            periodYear, periodMonth,
            electricityPreviousReading, electricityCurrentReading,
            waterPreviousReading, waterCurrentReading,
            electricityUnitPrice, waterUnitPrice,
            electricityPhotoUrl, waterPhotoUrl,
            meterReplaced, note);

        if (validation.IsError)
            return validation.Errors;

        var now = DateTime.UtcNow;
        var reading = new MeterReading(
            MeterReadingId.New(), tenantId, leaseId, roomId,
            periodYear, periodMonth,
            electricityPreviousReading, electricityCurrentReading,
            waterPreviousReading, waterCurrentReading,
            electricityUnitPrice, waterUnitPrice,
            electricityPhotoUrl, waterPhotoUrl,
            meterReplaced, note, createdByUserId, now);

        reading.RaiseDomainEvent(new MeterReadingCreatedDomainEvent(
            reading.Id, tenantId, leaseId, roomId, periodYear, periodMonth, now));

        return reading;
    }

    public ErrorOr<Success> Update(
        int periodYear,
        int periodMonth,
        decimal electricityPreviousReading,
        decimal electricityCurrentReading,
        decimal waterPreviousReading,
        decimal waterCurrentReading,
        long electricityUnitPrice,
        long waterUnitPrice,
        string? electricityPhotoUrl,
        string? waterPhotoUrl,
        bool meterReplaced,
        string? note)
    {
        if (Status != MeterReadingStatus.Draft)
            return MeterReadingErrors.InvalidStatusTransition;

        var validation = ValidateValues(
            periodYear, periodMonth,
            electricityPreviousReading, electricityCurrentReading,
            waterPreviousReading, waterCurrentReading,
            electricityUnitPrice, waterUnitPrice,
            electricityPhotoUrl, waterPhotoUrl,
            meterReplaced, note);

        if (validation.IsError)
            return validation.Errors;

        PeriodYear = periodYear;
        PeriodMonth = periodMonth;
        ElectricityPreviousReading = electricityPreviousReading;
        ElectricityCurrentReading = electricityCurrentReading;
        WaterPreviousReading = waterPreviousReading;
        WaterCurrentReading = waterCurrentReading;
        ElectricityUnitPrice = electricityUnitPrice;
        WaterUnitPrice = waterUnitPrice;
        ElectricityPhotoUrl = Normalize(electricityPhotoUrl);
        WaterPhotoUrl = Normalize(waterPhotoUrl);
        MeterReplaced = meterReplaced;
        Note = Normalize(note);
        Touch();

        RaiseDomainEvent(new MeterReadingUpdatedDomainEvent(
            Id, TenantId, LeaseId, RoomId, PeriodYear, PeriodMonth, UpdatedAt));

        return Result.Success;
    }

    public ErrorOr<Success> Submit()
    {
        if (Status != MeterReadingStatus.Draft)
            return MeterReadingErrors.InvalidStatusTransition;

        Status = MeterReadingStatus.PendingRenter;
        SubmittedAt = DateTime.UtcNow;
        Touch();

        RaiseDomainEvent(new MeterReadingSubmittedDomainEvent(
            Id, TenantId, LeaseId, RoomId, PeriodYear, PeriodMonth, UpdatedAt));

        return Result.Success;
    }

    public ErrorOr<Success> ConfirmByRenter()
    {
        if (Status != MeterReadingStatus.PendingRenter)
            return MeterReadingErrors.InvalidStatusTransition;

        Status = MeterReadingStatus.Confirmed;
        ConfirmedAt = DateTime.UtcNow;
        Touch();

        RaiseDomainEvent(new MeterReadingConfirmedDomainEvent(
            Id, TenantId, LeaseId, RoomId, PeriodYear, PeriodMonth, UpdatedAt));

        return Result.Success;
    }

    public ErrorOr<Success> Dispute(string? reason)
    {
        if (Status != MeterReadingStatus.PendingRenter)
            return MeterReadingErrors.InvalidStatusTransition;

        if (string.IsNullOrWhiteSpace(reason) || reason.Trim().Length > 1000)
            return MeterReadingErrors.InvalidDisputeReason;

        Status = MeterReadingStatus.Disputed;
        DisputedAt = DateTime.UtcNow;
        DisputeReason = reason.Trim();
        OwnerResponse = null;
        OwnerRespondedAt = null;
        Touch();

        RaiseDomainEvent(new MeterReadingDisputedDomainEvent(
            Id, TenantId, LeaseId, RoomId, PeriodYear, PeriodMonth, DisputeReason, UpdatedAt));

        return Result.Success;
    }

    public ErrorOr<Success> RespondToDispute(string? response)
    {
        if (Status != MeterReadingStatus.Disputed)
            return MeterReadingErrors.InvalidStatusTransition;

        if (string.IsNullOrWhiteSpace(response) || response.Trim().Length > 1000)
            return MeterReadingErrors.InvalidOwnerResponse;

        OwnerResponse = response.Trim();
        OwnerRespondedAt = DateTime.UtcNow;
        Status = MeterReadingStatus.PendingRenter;
        Touch();

        RaiseDomainEvent(new MeterReadingDisputeRespondedDomainEvent(
            Id, TenantId, LeaseId, RoomId, PeriodYear, PeriodMonth, UpdatedAt));

        return Result.Success;
    }

    /// <summary>Chỉ số đủ điều kiện tạo hóa đơn: đã xác nhận hoặc đã quá 72 giờ chờ Renter.</summary>
    public bool CanIssueInvoice(DateTime utcNow) =>
        Status == MeterReadingStatus.Confirmed
        || (Status == MeterReadingStatus.PendingRenter
            && SubmittedAt is { } submittedAt
            && utcNow >= submittedAt.AddHours(InvoiceGraceHours));

    /// <summary>Đủ 72 giờ nhưng Renter chưa xác nhận → hóa đơn mang cờ unconfirmedReading.</summary>
    public bool IsUnconfirmedForInvoice(DateTime utcNow) =>
        Status == MeterReadingStatus.PendingRenter
        && SubmittedAt is { } submittedAt
        && utcNow >= submittedAt.AddHours(InvoiceGraceHours);

    private static ErrorOr<Success> ValidateValues(
        int periodYear,
        int periodMonth,
        decimal electricityPreviousReading,
        decimal electricityCurrentReading,
        decimal waterPreviousReading,
        decimal waterCurrentReading,
        long electricityUnitPrice,
        long waterUnitPrice,
        string? electricityPhotoUrl,
        string? waterPhotoUrl,
        bool meterReplaced,
        string? note)
    {
        if (periodYear is < 2000 or > 2100 || periodMonth is < 1 or > 12)
            return MeterReadingErrors.InvalidPeriod;

        if (electricityPreviousReading < 0 || electricityCurrentReading < 0
            || waterPreviousReading < 0 || waterCurrentReading < 0)
            return MeterReadingErrors.InvalidReading;

        if (electricityUnitPrice < 0 || waterUnitPrice < 0)
            return MeterReadingErrors.InvalidAmount;

        if (electricityPhotoUrl?.Length > 500 || waterPhotoUrl?.Length > 500)
            return MeterReadingErrors.InvalidPhoto;

        if (note?.Length > 1000)
            return MeterReadingErrors.InvalidNote;

        if (meterReplaced)
        {
            if (string.IsNullOrWhiteSpace(note)
                || (string.IsNullOrWhiteSpace(electricityPhotoUrl)
                    && string.IsNullOrWhiteSpace(waterPhotoUrl)))
                return MeterReadingErrors.InvalidMeterReplacement;
        }
        else if (electricityCurrentReading < electricityPreviousReading
                 || waterCurrentReading < waterPreviousReading)
        {
            return MeterReadingErrors.InvalidReading;
        }

        return Result.Success;
    }

    private static string? Normalize(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    private void Touch() => UpdatedAt = DateTime.UtcNow;
}
