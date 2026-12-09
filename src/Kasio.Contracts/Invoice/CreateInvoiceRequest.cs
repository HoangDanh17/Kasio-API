namespace Kasio.Contracts.Invoice;

public sealed record CreateInvoiceRequest(
    Guid LeaseId,
    Guid MeterReadingId,
    long RoomRent,
    long ServiceFee,
    long OtherFee,
    DateOnly DueDate,
    string? Note = null);
