using ErrorOr;
using Kasio.Domain.Leases;
using Kasio.Domain.Leases.Events;
using Kasio.Domain.Rooms;
using Kasio.Domain.Tenants;
using Kasio.Domain.Users;
using Xunit;

namespace Kasio.UnitTests;

public sealed class LeaseTests
{
    private static readonly DateOnly StartDate = new(2026, 12, 10);
    private static readonly DateOnly EndDate = new(2027, 12, 10);

    [Fact]
    public void Create_sets_pending_status_and_normalizes_email()
    {
        var lease = CreateLease();

        Assert.Equal(LeaseStatus.PendingRenterSignature, lease.Status);
        Assert.Equal("renter@example.com", lease.RenterEmail);
        Assert.Equal(1, lease.CurrentRevisionNo);
        Assert.Equal(1, lease.Version);
        Assert.Single(lease.DomainEvents);
    }

    [Fact]
    public void Create_rejects_invalid_dates_money_and_due_day()
    {
        Assert.Equal("Lease.InvalidDates", CreateLeaseResult(endDate: StartDate).FirstError.Code);
        Assert.Equal("Lease.InvalidMoney", CreateLeaseResult(rent: -1).FirstError.Code);
        Assert.Equal("Lease.InvalidPaymentDueDay", CreateLeaseResult(paymentDueDay: 29).FirstError.Code);
    }

    [Fact]
    public void Activation_requires_a_live_invitation()
    {
        var lease = CreateLease();
        var renterId = UserId.New();

        lease.SetInvitation("hash", DateTime.UtcNow.AddHours(1));
        var activated = lease.Activate(renterId);

        Assert.False(activated.IsError);
        Assert.Equal(LeaseStatus.Active, lease.Status);
        Assert.Equal(renterId, lease.RepresentativeUserId);
        Assert.NotNull(lease.InvitationUsedAt);
        Assert.Equal(2, lease.CurrentRevisionNo);
        Assert.Contains(lease.DomainEvents, domainEvent => domainEvent is LeaseActivatedDomainEvent);
    }

    [Fact]
    public void Activation_rejects_an_expired_invitation()
    {
        var lease = CreateLease();
        lease.SetInvitation("hash", DateTime.UtcNow.AddMinutes(-1));

        var result = lease.Activate(UserId.New());

        Assert.True(result.IsError);
        Assert.Equal("Lease.InvitationExpired", result.FirstError.Code);
        Assert.Equal(LeaseStatus.PendingRenterSignature, lease.Status);
    }

    [Fact]
    public void Cancel_only_works_before_activation()
    {
        var lease = CreateLease();
        lease.SetInvitation("hash", DateTime.UtcNow.AddHours(1));

        var cancelled = lease.Cancel("Khách đổi ý");

        Assert.False(cancelled.IsError);
        Assert.Equal(LeaseStatus.Cancelled, lease.Status);
        Assert.Equal(2, lease.CurrentRevisionNo);

        var activeLease = CreateLease();
        activeLease.SetInvitation("hash", DateTime.UtcNow.AddHours(1));
        activeLease.Activate(UserId.New());

        Assert.Equal("Lease.InvalidStatusTransition", activeLease.Cancel("late").FirstError.Code);
    }

    [Fact]
    public void Renew_updates_terms_and_advances_revision()
    {
        var lease = Activate(CreateLease());

        var renewed = lease.Renew(new DateOnly(2028, 12, 10), 1_800_000, "Gia hạn");

        Assert.False(renewed.IsError);
        Assert.Equal(new DateOnly(2028, 12, 10), lease.EndDate);
        Assert.Equal(1_800_000, lease.Rent);
        Assert.Equal(LeaseStatus.Active, lease.Status);
        Assert.Equal(3, lease.CurrentRevisionNo);
    }

    [Fact]
    public void Terminate_requires_an_active_lease()
    {
        var pending = CreateLease();
        Assert.Equal("Lease.InvalidStatusTransition", pending.Terminate("early").FirstError.Code);

        var lease = Activate(CreateLease());
        var terminated = lease.Terminate("Khách trả phòng");

        Assert.False(terminated.IsError);
        Assert.Equal(LeaseStatus.Terminated, lease.Status);
        Assert.NotNull(lease.TerminatedAt);
        Assert.Equal(3, lease.CurrentRevisionNo);
    }

    [Fact]
    public void MarkEndingSoon_requires_active_lease_and_30_day_window()
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var lease = Activate(CreateLeaseResult(endDate: today.AddDays(20)).Value);

        var marked = lease.MarkEndingSoon(today);

        Assert.False(marked.IsError);
        Assert.Equal(LeaseStatus.EndingSoon, lease.Status);
        Assert.Contains(
            lease.DomainEvents,
            domainEvent => domainEvent is LeaseEndingSoonDomainEvent);
    }

    private static Lease Activate(Lease lease)
    {
        lease.SetInvitation("hash", DateTime.UtcNow.AddHours(1));
        Assert.False(lease.Activate(UserId.New()).IsError);
        return lease;
    }

    private static Lease CreateLease() => CreateLeaseResult().Value;

    private static ErrorOr<Lease> CreateLeaseResult(
        DateOnly? endDate = null,
        long rent = 1_500_000,
        int paymentDueDay = 5) =>
        Lease.Create(
            TenantId.New(),
            RoomId.New(),
            "Renter",
            "RENTER@Example.com",
            "0901234567",
            "2 Lê Lợi",
            Gender.Male,
            new DateTime(1995, 5, 5, 0, 0, 0, DateTimeKind.Utc),
            StartDate,
            endDate ?? EndDate,
            rent,
            1_500_000,
            "Monthly",
            paymentDueDay,
            LeaseTemplateId.New(),
            1);
}
