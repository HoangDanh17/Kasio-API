namespace Kasio.Contracts.Invoice;

public sealed record CreateInvoiceRequest(
    Guid LeaseId,
    int PeriodYear,
    int PeriodMonth,
    long RoomRent,
    long Electricity,
    long Water,
    long ServiceFee,
    long OtherFee,
    DateOnly DueDate,
    string? Note = null,
    decimal ElectricityUsage = 0,
    decimal WaterUsage = 0,
    long ElectricityUnitPrice = 0,
    long WaterUnitPrice = 0,
    decimal ElectricityPreviousReading = 0,
    decimal ElectricityCurrentReading = 0,
    decimal WaterPreviousReading = 0,
    decimal WaterCurrentReading = 0);
