namespace Kasio.Domain.Invoices.Events;

public static class InvoiceEventTypes
{
    public const string Created = "Invoice.Created";
    public const string RenterConfirmed = "Invoice.RenterConfirmed";
    public const string RenterDisputed = "Invoice.RenterDisputed";
    public const string DisputeResponded = "Invoice.DisputeResponded";
    public const string DueDateExtended = "Invoice.DueDateExtended";
    public const string PaymentSubmitted = "Invoice.PaymentSubmitted";
    public const string PaymentConfirmed = "Invoice.PaymentConfirmed";
    public const string MarkedOverdue = "Invoice.MarkedOverdue";
    public const string Voided = "Invoice.Voided";
    public const string UnconfirmedIssued = "Invoice.UnconfirmedIssued";
}
