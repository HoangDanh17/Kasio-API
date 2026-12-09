using Kasio.Domain.Invoices;
using Kasio.Domain.Invoices.Events;
using Kasio.Domain.Leases;
using Kasio.Domain.MeterReadings;
using Kasio.Domain.Rooms;
using Kasio.Domain.Tenants;
using Xunit;

namespace Kasio.UnitTests;

public sealed class InvoiceConfirmationTests
{
    [Fact]
    public void Create_starts_pending_and_records_meter_reading()
    {
        var meterReadingId = MeterReadingId.New();
        var invoice = CreateInvoice(meterReadingId: meterReadingId);

        Assert.Equal(InvoiceStatus.PendingRenterConfirmation, invoice.Status);
        Assert.Equal(meterReadingId, invoice.MeterReadingId);
        Assert.False(invoice.UnconfirmedReading);
        Assert.False(invoice.UnconfirmedInvoice);
        Assert.Contains(invoice.DomainEvents, domainEvent => domainEvent is InvoiceCreatedDomainEvent);
    }

    [Fact]
    public void Renter_confirmation_issues_the_invoice()
    {
        var invoice = CreateInvoice();

        var result = invoice.ConfirmByRenter();

        Assert.False(result.IsError);
        Assert.Equal(InvoiceStatus.Issued, invoice.Status);
        Assert.Contains(
            invoice.DomainEvents,
            domainEvent => domainEvent is InvoiceRenterConfirmedDomainEvent);
    }

    [Fact]
    public void Dispute_and_owner_response_return_to_pending()
    {
        var invoice = CreateInvoice();

        var disputed = invoice.Dispute("Sai chỉ số điện");
        Assert.False(disputed.IsError);
        Assert.Equal(InvoiceStatus.Disputed, invoice.Status);

        var responded = invoice.RespondToDispute("Đã kiểm tra lại");
        Assert.False(responded.IsError);
        Assert.Equal(InvoiceStatus.PendingRenterConfirmation, invoice.Status);
    }

    [Fact]
    public void Auto_issue_requires_72_hours()
    {
        var invoice = CreateInvoice();

        var tooEarly = invoice.MarkUnconfirmedIssued(DateTime.UtcNow);
        var issued = invoice.MarkUnconfirmedIssued(DateTime.UtcNow.AddHours(73));

        Assert.True(tooEarly.IsError);
        Assert.Equal("Invoice.InvoiceNotDueForAutoIssue", tooEarly.FirstError.Code);
        Assert.False(issued.IsError);
        Assert.Equal(InvoiceStatus.Issued, invoice.Status);
        Assert.True(invoice.UnconfirmedInvoice);
        Assert.Contains(
            invoice.DomainEvents,
            domainEvent => domainEvent is InvoiceUnconfirmedIssuedDomainEvent);
    }

    [Fact]
    public void Renter_can_still_confirm_or_dispute_an_auto_issued_invoice()
    {
        var confirmable = CreateInvoice();
        confirmable.MarkUnconfirmedIssued(DateTime.UtcNow.AddHours(73));

        var confirmed = confirmable.ConfirmByRenter();

        Assert.False(confirmed.IsError);
        Assert.Equal(InvoiceStatus.Issued, confirmable.Status);
        Assert.False(confirmable.UnconfirmedInvoice);

        var disputable = CreateInvoice();
        disputable.MarkUnconfirmedIssued(DateTime.UtcNow.AddHours(73));

        var disputed = disputable.Dispute("Vẫn sai chỉ số");

        Assert.False(disputed.IsError);
        Assert.Equal(InvoiceStatus.Disputed, disputable.Status);
        Assert.False(disputable.UnconfirmedInvoice);
    }

    [Fact]
    public void Overdue_only_applies_to_issued_invoices_past_due()
    {
        var invoice = CreateInvoice(dueDate: new DateOnly(2026, 1, 1));
        invoice.ConfirmByRenter();

        var result = invoice.MarkOverdue();

        Assert.False(result.IsError);
        Assert.Equal(InvoiceStatus.Overdue, invoice.Status);
        Assert.Contains(
            invoice.DomainEvents,
            domainEvent => domainEvent is InvoiceMarkedOverdueDomainEvent);
    }

    [Fact]
    public void Voided_invoice_cannot_be_confirmed()
    {
        var invoice = CreateInvoice();
        invoice.Void();

        var result = invoice.ConfirmByRenter();

        Assert.True(result.IsError);
        Assert.Equal(InvoiceStatus.Void, invoice.Status);
    }

    private static Invoice CreateInvoice(
        DateOnly? dueDate = null,
        MeterReadingId? meterReadingId = null)
    {
        var result = Invoice.Create(
            TenantId.New(),
            LeaseId.New(),
            RoomId.New(),
            "P101",
            "Nguyen Van A",
            2026,
            12,
            1_000_000,
            175_000,
            60_000,
            0,
            0,
            dueDate ?? new DateOnly(2027, 1, 5),
            electricityUsage: 50,
            waterUsage: 5,
            electricityUnitPrice: 3500,
            waterUnitPrice: 12000,
            electricityPreviousReading: 100,
            electricityCurrentReading: 150,
            waterPreviousReading: 50,
            waterCurrentReading: 55,
            meterReadingId: meterReadingId ?? MeterReadingId.New());

        Assert.False(result.IsError);
        return result.Value;
    }
}
