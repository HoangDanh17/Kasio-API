namespace Kasio.Domain.Notifications;

/// <summary>Loại thông báo in-app; dùng chuỗi ổn định để client lọc/hiển thị.</summary>
public static class NotificationType
{
    public const string InvoiceIssued = "invoice.issued";
    public const string InvoiceDueSoon = "invoice.due-soon";
    public const string InvoiceOverdue = "invoice.overdue";
    public const string TicketCreated = "ticket.created";
    public const string TicketUpdated = "ticket.updated";
    public const string TicketMessage = "ticket.message";
    public const string ConditionReportSubmitted = "condition-report.submitted";
    public const string ConditionReportConfirmed = "condition-report.confirmed";
    public const string ConditionReportDisputed = "condition-report.disputed";
    public const string ConditionReportLocked = "condition-report.locked";
}
