using Kasio.Contracts.Invoice;
using Kasio.Domain.Invoices;

namespace Kasio.Application.Invoices;

internal static class InvoiceMapping
{
    public static InvoiceResponse ToResponse(Invoice invoice) => new(
        invoice.Id.Value,
        invoice.TenantId.Value,
        invoice.LeaseId.Value,
        invoice.MeterReadingId?.Value,
        invoice.RoomId.Value,
        invoice.RoomCode,
        invoice.RenterFullName,
        invoice.PeriodYear,
        invoice.PeriodMonth,
        invoice.RoomRent,
        invoice.Electricity,
        invoice.Water,
        invoice.ServiceFee,
        invoice.OtherFee,
        invoice.ElectricityUsage,
        invoice.WaterUsage,
        invoice.ElectricityPreviousReading,
        invoice.ElectricityCurrentReading,
        invoice.WaterPreviousReading,
        invoice.WaterCurrentReading,
        invoice.ElectricityUnitPrice,
        invoice.WaterUnitPrice,
        invoice.Total,
        invoice.Status.ToString(),
        invoice.UnconfirmedReading,
        invoice.UnconfirmedInvoice,
        invoice.DueDate,
        invoice.Note,
        invoice.PaymentProofUrl,
        invoice.DisputeReason,
        invoice.OwnerDisputeResponse,
        invoice.DisputeRespondedAt,
        invoice.CreatedAt,
        invoice.UpdatedAt,
        invoice.PaidAt);
}
