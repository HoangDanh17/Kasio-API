using ErrorOr;
using Kasio.Domain.Common;
using Kasio.Domain.Leases.Events;
using Kasio.Domain.Rooms;
using Kasio.Domain.Tenants;
using Kasio.Domain.Users;

namespace Kasio.Domain.Leases;

/// <summary>Hợp đồng thuê phòng; một Room tối đa một Lease Active.</summary>
public sealed class Lease : AggregateRoot<LeaseId>
{
    public TenantId TenantId { get; private set; }
    public RoomId RoomId { get; private set; }
    public UserId? RepresentativeUserId { get; private set; }
    public string RenterFullName { get; private set; } = null!;
    public string RenterEmail { get; private set; } = null!;
    public string RenterPhone { get; private set; } = null!;
    public string RenterAddress { get; private set; } = null!;
    public Gender RenterGender { get; private set; }
    public DateTime RenterDob { get; private set; }
    public LeaseTemplateId TemplateId { get; private set; }
    public int TemplateVersion { get; private set; }
    public int CurrentRevisionNo { get; private set; } = 1;
    public DateOnly StartDate { get; private set; }
    public DateOnly EndDate { get; private set; }
    public long Rent { get; private set; }
    public long Deposit { get; private set; }
    public string BillingCycle { get; private set; } = null!;
    public int PaymentDueDay { get; private set; }
    public LeaseStatus Status { get; private set; } = LeaseStatus.PendingRenterSignature;
    public int Version { get; private set; } = 1;
    public DateTime? HandoverAt { get; private set; }
    public DateTime? TerminatedAt { get; private set; }
    public string? TerminationReason { get; private set; }
    public string? InvitationTokenHash { get; private set; }
    public DateTime? InvitationExpiresAt { get; private set; }
    public DateTime? InvitationUsedAt { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime UpdatedAt { get; private set; }

    private Lease() { }

    private Lease(
        LeaseId id,
        TenantId tenantId,
        RoomId roomId,
        string renterFullName,
        string renterEmail,
        string renterPhone,
        string renterAddress,
        Gender renterGender,
        DateTime renterDob,
        DateOnly startDate,
        DateOnly endDate,
        long rent,
        long deposit,
        string billingCycle,
        int paymentDueDay,
        LeaseTemplateId templateId,
        int templateVersion,
        DateTime createdAt)
    {
        Id = id;
        TenantId = tenantId;
        RoomId = roomId;
        RenterFullName = renterFullName;
        RenterEmail = renterEmail;
        RenterPhone = renterPhone;
        RenterAddress = renterAddress;
        RenterGender = renterGender;
        RenterDob = renterDob;
        StartDate = startDate;
        EndDate = endDate;
        Rent = rent;
        Deposit = deposit;
        BillingCycle = billingCycle;
        PaymentDueDay = paymentDueDay;
        TemplateId = templateId;
        TemplateVersion = templateVersion;
        CurrentRevisionNo = 1;
        Status = LeaseStatus.PendingRenterSignature;
        Version = 1;
        CreatedAt = createdAt;
        UpdatedAt = createdAt;
    }

    public static ErrorOr<Lease> Create(
        TenantId tenantId,
        RoomId roomId,
        string renterFullName,
        string renterEmail,
        string renterPhone,
        string renterAddress,
        Gender renterGender,
        DateTime renterDob,
        DateOnly startDate,
        DateOnly endDate,
        long rent,
        long deposit,
        string billingCycle,
        int paymentDueDay,
        LeaseTemplateId templateId,
        int templateVersion)
    {
        if (tenantId.Value == Guid.Empty)
            return LeaseErrors.InvalidTenant;

        if (roomId.Value == Guid.Empty)
            return LeaseErrors.InvalidRoom;

        if (string.IsNullOrWhiteSpace(renterFullName)
            || string.IsNullOrWhiteSpace(renterEmail)
            || string.IsNullOrWhiteSpace(renterPhone)
            || string.IsNullOrWhiteSpace(renterAddress))
            return LeaseErrors.InvalidRenter;

        if (startDate >= endDate)
            return LeaseErrors.InvalidDates;

        if (rent < 0 || deposit < 0)
            return LeaseErrors.InvalidMoney;

        if (string.IsNullOrWhiteSpace(billingCycle))
            return LeaseErrors.InvalidBillingCycle;

        if (paymentDueDay is < 1 or > 28)
            return LeaseErrors.InvalidPaymentDueDay;

        var now = DateTime.UtcNow;

        var lease = new Lease(
            LeaseId.New(),
            tenantId,
            roomId,
            renterFullName.Trim(),
            EmailNormalizer.Normalize(renterEmail),
            renterPhone.Trim(),
            renterAddress.Trim(),
            renterGender,
            renterDob,
            startDate,
            endDate,
            rent,
            deposit,
            billingCycle.Trim(),
            paymentDueDay,
            templateId,
            templateVersion,
            now);

        lease.RaiseDomainEvent(new LeaseCreatedDomainEvent(
            lease.Id,
            lease.TenantId,
            lease.RoomId,
            lease.RenterEmail,
            lease.StartDate,
            lease.EndDate,
            lease.Rent,
            lease.Deposit,
            DateTime.UtcNow));

        return lease;
    }

    public ErrorOr<Success> SetInvitation(string tokenHash, DateTime expiresAt)
    {
        if (string.IsNullOrWhiteSpace(tokenHash))
            return LeaseErrors.InvitationExpired;

        InvitationTokenHash = tokenHash;
        InvitationExpiresAt = expiresAt;
        InvitationUsedAt = null;
        Touch();

        return Result.Success;
    }

    public ErrorOr<Success> Activate(UserId representativeUserId)
    {
        if (Status != LeaseStatus.PendingRenterSignature)
            return LeaseErrors.InvalidStatusTransition;

        if (InvitationExpiresAt is { } expiresAt && expiresAt <= DateTime.UtcNow)
            return LeaseErrors.InvitationExpired;

        RepresentativeUserId = representativeUserId;
        Status = LeaseStatus.Active;
        InvitationUsedAt = DateTime.UtcNow;
        CurrentRevisionNo++;
        Touch();

        RaiseDomainEvent(new LeaseActivatedDomainEvent(
            Id, TenantId, RoomId, representativeUserId, DateTime.UtcNow));

        return Result.Success;
    }

    public ErrorOr<Success> Cancel(string reason)
    {
        if (Status != LeaseStatus.PendingRenterSignature)
            return LeaseErrors.InvalidStatusTransition;

        Status = LeaseStatus.Cancelled;
        InvitationUsedAt = DateTime.UtcNow;
        CurrentRevisionNo++;
        Touch();

        RaiseDomainEvent(new LeaseCancelledDomainEvent(
            Id, TenantId, string.IsNullOrWhiteSpace(reason) ? "Cancelled" : reason.Trim(), DateTime.UtcNow));

        return Result.Success;
    }

    public ErrorOr<Success> Renew(DateOnly endDate, long rent, string reason)
    {
        if (Status is not (LeaseStatus.Active or LeaseStatus.EndingSoon))
            return LeaseErrors.InvalidStatusTransition;

        if (endDate <= StartDate)
            return LeaseErrors.InvalidDates;

        if (rent < 0)
            return LeaseErrors.InvalidMoney;

        EndDate = endDate;
        Rent = rent;
        Status = LeaseStatus.Active;
        CurrentRevisionNo++;
        Touch();

        RaiseDomainEvent(new LeaseRenewedDomainEvent(
            Id, TenantId, EndDate, Rent, CurrentRevisionNo,
            string.IsNullOrWhiteSpace(reason) ? "Renewal" : reason.Trim(), DateTime.UtcNow));

        return Result.Success;
    }

    public ErrorOr<Success> Terminate(string reason)
    {
        if (Status is not (LeaseStatus.Active or LeaseStatus.EndingSoon))
            return LeaseErrors.InvalidStatusTransition;

        Status = LeaseStatus.Terminated;
        TerminatedAt = DateTime.UtcNow;
        TerminationReason = string.IsNullOrWhiteSpace(reason) ? "Terminated" : reason.Trim();
        CurrentRevisionNo++;
        Touch();

        RaiseDomainEvent(new LeaseTerminatedDomainEvent(
            Id, TenantId, TerminationReason, CurrentRevisionNo, DateTime.UtcNow));

        return Result.Success;
    }

    public ErrorOr<Success> MarkHandover()
    {
        if (Status != LeaseStatus.Active)
            return LeaseErrors.InvalidStatusTransition;

        HandoverAt = DateTime.UtcNow;
        Touch();

        RaiseDomainEvent(new LeaseHandoverRecordedDomainEvent(
            Id, TenantId, HandoverAt.Value, DateTime.UtcNow));

        return Result.Success;
    }

    /// <summary>Job hàng ngày: Lease còn ≤ 30 ngày thì chuyển EndingSoon, không tự Terminated.</summary>
    public ErrorOr<Success> MarkEndingSoon(DateOnly today)
    {
        if (Status != LeaseStatus.Active)
            return LeaseErrors.InvalidStatusTransition;

        if (EndDate < today || EndDate > today.AddDays(30))
            return LeaseErrors.InvalidStatusTransition;

        Status = LeaseStatus.EndingSoon;
        CurrentRevisionNo++;
        Touch();

        RaiseDomainEvent(new LeaseEndingSoonDomainEvent(
            Id, TenantId, EndDate, CurrentRevisionNo, DateTime.UtcNow));

        return Result.Success;
    }

    private void Touch()
    {
        Version++;
        UpdatedAt = DateTime.UtcNow;
    }
}
