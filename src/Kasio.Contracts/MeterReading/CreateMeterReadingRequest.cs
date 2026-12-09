namespace Kasio.Contracts.MeterReading;

public sealed record CreateMeterReadingRequest(
    Guid LeaseId,
    int PeriodYear,
    int PeriodMonth,
    decimal ElectricityPreviousReading,
    decimal ElectricityCurrentReading,
    decimal WaterPreviousReading,
    decimal WaterCurrentReading,
    long ElectricityUnitPrice,
    long WaterUnitPrice,
    string? ElectricityPhotoUrl = null,
    string? WaterPhotoUrl = null,
    bool MeterReplaced = false,
    string? Note = null);
