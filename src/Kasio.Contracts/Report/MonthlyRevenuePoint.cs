namespace Kasio.Contracts.Report;

public sealed record MonthlyRevenuePoint(
    int Year,
    int Month,
    long Revenue,
    int InvoiceCount,
    int PaidInvoiceCount);
