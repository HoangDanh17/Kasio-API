namespace Kasio.Domain.Invoices;

public enum InvoiceStatus
{
    PendingRenterConfirmation = 0,
    Issued = 1,
    PaymentSubmitted = 2,
    Paid = 3,
    Overdue = 4,
    Disputed = 5,
    Void = 6
}
