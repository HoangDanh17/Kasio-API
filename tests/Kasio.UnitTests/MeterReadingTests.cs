using Kasio.Domain.Leases;
using Kasio.Domain.MeterReadings;
using Kasio.Domain.MeterReadings.Events;
using Kasio.Domain.Rooms;
using Kasio.Domain.Tenants;
using Kasio.Domain.Users;
using Xunit;

namespace Kasio.UnitTests;

public sealed class MeterReadingTests
{
    [Fact]
    public void Create_starts_as_draft_and_raises_created_event()
    {
        var reading = CreateReading();

        Assert.Equal(MeterReadingStatus.Draft, reading.Status);
        Assert.Equal(50m, reading.ElectricityUsage);
        Assert.Equal(5m, reading.WaterUsage);
        Assert.Contains(reading.DomainEvents, domainEvent => domainEvent is MeterReadingCreatedDomainEvent);
    }

    [Fact]
    public void Submit_then_confirm_moves_through_pending_to_confirmed()
    {
        var reading = CreateReading();

        var submitted = reading.Submit();
        var confirmed = reading.ConfirmByRenter();

        Assert.False(submitted.IsError);
        Assert.False(confirmed.IsError);
        Assert.Equal(MeterReadingStatus.Confirmed, reading.Status);
        Assert.NotNull(reading.ConfirmedAt);
        Assert.Contains(reading.DomainEvents, domainEvent => domainEvent is MeterReadingConfirmedDomainEvent);
    }

    [Fact]
    public void Dispute_requires_a_reason_and_owner_response_returns_to_pending()
    {
        var reading = CreateReading();
        reading.Submit();

        var missingReason = reading.Dispute(" ");
        Assert.True(missingReason.IsError);
        Assert.Equal("MeterReading.InvalidDisputeReason", missingReason.FirstError.Code);

        var disputed = reading.Dispute("Chỉ số điện thực tế thấp hơn");
        Assert.False(disputed.IsError);
        Assert.Equal(MeterReadingStatus.Disputed, reading.Status);

        var responded = reading.RespondToDispute("Đã kiểm tra lại đồng hồ");
        Assert.False(responded.IsError);
        Assert.Equal(MeterReadingStatus.PendingRenter, reading.Status);
        Assert.Equal("Đã kiểm tra lại đồng hồ", reading.OwnerResponse);
    }

    [Fact]
    public void Invoice_grace_period_is_72_hours_from_submission()
    {
        var reading = CreateReading();
        reading.Submit();

        Assert.False(reading.CanIssueInvoice(DateTime.UtcNow));
        Assert.False(reading.IsUnconfirmedForInvoice(DateTime.UtcNow));
        Assert.True(reading.CanIssueInvoice(DateTime.UtcNow.AddHours(73)));
        Assert.True(reading.IsUnconfirmedForInvoice(DateTime.UtcNow.AddHours(73)));
    }

    [Fact]
    public void Confirmed_reading_can_always_be_invoiced()
    {
        var reading = CreateReading();
        reading.Submit();
        reading.ConfirmByRenter();

        Assert.True(reading.CanIssueInvoice(DateTime.UtcNow));
        Assert.False(reading.IsUnconfirmedForInvoice(DateTime.UtcNow));
    }

    [Fact]
    public void Meter_replacement_requires_note_and_photo()
    {
        var missing = MeterReading.Create(
            TenantId.New(), LeaseId.New(), RoomId.New(), 2026, 12,
            100, 5, 50, 2, 3500, 12000,
            null, null, true, null, UserId.New());

        Assert.True(missing.IsError);
        Assert.Equal("MeterReading.InvalidMeterReplacement", missing.FirstError.Code);
    }

    [Fact]
    public void Meter_replacement_allows_current_reading_to_be_lower()
    {
        var reading = CreateReading(meterReplaced: true);

        Assert.Equal(150m, reading.ElectricityUsage);
        Assert.Equal(55m, reading.WaterUsage);
    }

    [Fact]
    public void Readings_must_not_decrease_without_replacement()
    {
        var result = MeterReading.Create(
            TenantId.New(), LeaseId.New(), RoomId.New(), 2026, 12,
            100, 99, 50, 55, 3500, 12000,
            null, null, false, null, UserId.New());

        Assert.True(result.IsError);
        Assert.Equal("MeterReading.InvalidReading", result.FirstError.Code);
    }

    private static MeterReading CreateReading(bool meterReplaced = false)
    {
        var result = MeterReading.Create(
            TenantId.New(),
            LeaseId.New(),
            RoomId.New(),
            2026,
            12,
            100,
            150,
            50,
            55,
            3500,
            12000,
            meterReplaced ? "https://files.local/electricity.jpg" : null,
            null,
            meterReplaced,
            meterReplaced ? "Thay đồng hồ mới" : null,
            UserId.New());

        Assert.False(result.IsError);
        return result.Value;
    }
}
