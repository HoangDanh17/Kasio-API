using ErrorOr;
using Kasio.Domain.Common;
using Kasio.Domain.Leases;
using Kasio.Domain.Rooms;
using Kasio.Domain.Tenants;

namespace Kasio.Domain.Invoices;

/// <summary>Hóa đơn tiền phòng + điện + nước + dịch vụ của một kỳ thuê.</summary>
public sealed class Invoice : AggregateRoot<InvoiceId>
{
    public TenantId TenantId { get; private set; }
    public LeaseId LeaseId { get; private set; }
    public RoomId RoomId { get; private set; }
    public string RoomCode { get; private set; } = null!;
    public string RenterFullName { get; private set; } = null!;
    public int PeriodYear { get; private set; }
    public int PeriodMonth { get; private set; }
    public long RoomRent { get; private set; }
    public long Electricity { get; private set; }
    public long Water { get; private set; }
    public long ServiceFee { get; private set; }
    public long OtherFee { get; private set; }
    public decimal ElectricityUsage { get; private set; }
    public decimal WaterUsage { get; private set; }
    public decimal ElectricityPreviousReading { get; private set; }
    public decimal ElectricityCurrentReading { get; private set; }
    public decimal WaterPreviousReading { get; private set; }
    public decimal WaterCurrentReading { get; private set; }
    public long ElectricityUnitPrice { get; private set; }
    public long WaterUnitPrice { get; private set; }
    public long Total => RoomRent + Electricity + Water + ServiceFee + OtherFee;
    public InvoiceStatus Status { get; private set; } = InvoiceStatus.PendingRenterConfirmation;
    public DateOnly DueDate { get; private set; }
    public string? Note { get; private set; }
    public string? PaymentProofUrl { get; private set; }
    public string? DisputeReason { get; private set; }
    public string? OwnerDisputeResponse { get; private set; }
    public DateTime? DisputeRespondedAt { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime UpdatedAt { get; private set; }
    public DateTime? PaidAt { get; private set; }

    private Invoice() { }

    private Invoice(
        InvoiceId id,
        TenantId tenantId,
        LeaseId leaseId,
        RoomId roomId,
        string roomCode,
        string renterFullName,
        int periodYear,
        int periodMonth,
        long roomRent,
        long electricity,
        long water,
        long serviceFee,
        long otherFee,
        DateOnly dueDate,
        string? note,
        decimal electricityUsage,
        decimal waterUsage,
        long electricityUnitPrice,
        long waterUnitPrice,
        decimal electricityPreviousReading,
        decimal electricityCurrentReading,
        decimal waterPreviousReading,
        decimal waterCurrentReading,
        DateTime createdAt)
    {
        Id = id;
        TenantId = tenantId;
        LeaseId = leaseId;
        RoomId = roomId;
        RoomCode = roomCode;
        RenterFullName = renterFullName;
        PeriodYear = periodYear;
        PeriodMonth = periodMonth;
        RoomRent = roomRent;
        Electricity = electricity;
        Water = water;
        ServiceFee = serviceFee;
        OtherFee = otherFee;
        ElectricityUsage = electricityUsage;
        WaterUsage = waterUsage;
        ElectricityPreviousReading = electricityPreviousReading;
        ElectricityCurrentReading = electricityCurrentReading;
        WaterPreviousReading = waterPreviousReading;
        WaterCurrentReading = waterCurrentReading;
        ElectricityUnitPrice = electricityUnitPrice;
        WaterUnitPrice = waterUnitPrice;
        DueDate = dueDate;
        Note = string.IsNullOrWhiteSpace(note) ? null : note.Trim();
        Status = InvoiceStatus.PendingRenterConfirmation;
        CreatedAt = createdAt;
        UpdatedAt = createdAt;
    }

    public static ErrorOr<Invoice> Create(
        TenantId tenantId,
        LeaseId leaseId,
        RoomId roomId,
        string roomCode,
        string renterFullName,
        int periodYear,
        int periodMonth,
        long roomRent,
        long electricity,
        long water,
        long serviceFee,
        long otherFee,
        DateOnly dueDate,
        string? note = null,
        decimal electricityUsage = 0,
        decimal waterUsage = 0,
        long electricityUnitPrice = 0,
        long waterUnitPrice = 0,
        decimal electricityPreviousReading = 0,
        decimal electricityCurrentReading = 0,
        decimal waterPreviousReading = 0,
        decimal waterCurrentReading = 0)
    {
        if (tenantId.Value == Guid.Empty)
            return InvoiceErrors.InvalidTenant;

        if (leaseId.Value == Guid.Empty)
            return InvoiceErrors.InvalidLease;

        if (periodYear is < 2000 or > 2100 || periodMonth is < 1 or > 12)
            return InvoiceErrors.InvalidPeriod;

        if (roomRent < 0 || electricity < 0 || water < 0 || serviceFee < 0 || otherFee < 0
            || electricityUsage < 0 || waterUsage < 0
            || electricityUnitPrice < 0 || waterUnitPrice < 0
            || electricityPreviousReading < 0 || electricityCurrentReading < 0
            || waterPreviousReading < 0 || waterCurrentReading < 0)
            return InvoiceErrors.InvalidAmount;

        if (electricityCurrentReading < electricityPreviousReading
            || waterCurrentReading < waterPreviousReading)
            return InvoiceErrors.InvalidMeterReading;

        if (dueDate == default)
            return InvoiceErrors.InvalidDueDate;

        var now = DateTime.UtcNow;

        return new Invoice(
            InvoiceId.New(),
            tenantId,
            leaseId,
            roomId,
            roomCode.Trim(),
            renterFullName.Trim(),
            periodYear,
            periodMonth,
            roomRent,
            electricity,
            water,
            serviceFee,
            otherFee,
            dueDate,
            note,
            electricityUsage,
            waterUsage,
            electricityUnitPrice,
            waterUnitPrice,
            electricityPreviousReading,
            electricityCurrentReading,
            waterPreviousReading,
            waterCurrentReading,
            now);
    }

    public ErrorOr<Success> ConfirmByRenter()
    {
        if (Status != InvoiceStatus.PendingRenterConfirmation)
            return InvoiceErrors.InvalidStatusTransition;

        Status = InvoiceStatus.Issued;
        Touch();
        return Result.Success;
    }

    public ErrorOr<Success> Dispute(string? reason = null)
    {
        if (Status != InvoiceStatus.PendingRenterConfirmation)
            return InvoiceErrors.InvalidStatusTransition;

        Status = InvoiceStatus.Disputed;
        DisputeReason = string.IsNullOrWhiteSpace(reason) ? null : reason.Trim();
        OwnerDisputeResponse = null;
        DisputeRespondedAt = null;
        Touch();
        return Result.Success;
    }

    /// <summary>
    /// Chủ trọ phản hồi khiếu nại. Hóa đơn quay lại bước người thuê xác nhận
    /// để hai bên chốt lại nội dung trước khi thanh toán.
    /// </summary>
    public ErrorOr<Success> RespondToDispute(string? response)
    {
        if (Status != InvoiceStatus.Disputed)
            return InvoiceErrors.InvalidStatusTransition;

        if (string.IsNullOrWhiteSpace(response))
            return InvoiceErrors.InvalidDisputeResponse;

        OwnerDisputeResponse = response.Trim();
        DisputeRespondedAt = DateTime.UtcNow;
        Status = InvoiceStatus.PendingRenterConfirmation;
        Touch();
        return Result.Success;
    }

    /// <summary>Gia hạn hạn thanh toán cho hóa đơn chưa tất toán.</summary>
    public ErrorOr<Success> ExtendDueDate(int days)
    {
        if (days is < 1 or > 90)
            return InvoiceErrors.InvalidExtensionDays;

        if (Status is InvoiceStatus.Paid or InvoiceStatus.Void)
            return InvoiceErrors.CannotExtendInvoice;

        DueDate = DueDate.AddDays(days);

        if (Status == InvoiceStatus.Overdue
            && DueDate >= DateOnly.FromDateTime(DateTime.UtcNow))
            Status = InvoiceStatus.Issued;

        Touch();
        return Result.Success;
    }

    public ErrorOr<Success> SubmitPayment(string? proofUrl = null)
    {
        if (Status is not (InvoiceStatus.Issued or InvoiceStatus.Overdue))
            return InvoiceErrors.InvalidStatusTransition;

        Status = InvoiceStatus.PaymentSubmitted;

        if (!string.IsNullOrWhiteSpace(proofUrl))
            PaymentProofUrl = proofUrl.Trim();

        Touch();
        return Result.Success;
    }

    public ErrorOr<Success> ConfirmPayment()
    {
        if (Status is not (InvoiceStatus.Issued or InvoiceStatus.PaymentSubmitted or InvoiceStatus.Overdue))
            return InvoiceErrors.InvalidStatusTransition;

        Status = InvoiceStatus.Paid;
        PaidAt = DateTime.UtcNow;
        Touch();
        return Result.Success;
    }

    public ErrorOr<Success> MarkOverdue()
    {
        if (Status != InvoiceStatus.Issued || DueDate >= DateOnly.FromDateTime(DateTime.UtcNow))
            return InvoiceErrors.InvalidStatusTransition;

        Status = InvoiceStatus.Overdue;
        Touch();
        return Result.Success;
    }

    public ErrorOr<Success> Void()
    {
        if (Status == InvoiceStatus.Paid)
            return InvoiceErrors.InvalidStatusTransition;

        Status = InvoiceStatus.Void;
        Touch();
        return Result.Success;
    }

    public bool IsOutstanding => Status is
        InvoiceStatus.PendingRenterConfirmation or
        InvoiceStatus.Issued or
        InvoiceStatus.PaymentSubmitted or
        InvoiceStatus.Overdue or
        InvoiceStatus.Disputed;

    private void Touch()
    {
        UpdatedAt = DateTime.UtcNow;
    }
}
