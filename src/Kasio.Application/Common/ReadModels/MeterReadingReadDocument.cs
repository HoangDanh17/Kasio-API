using Kasio.Domain.MeterReadings;

namespace Kasio.Application.Common.ReadModels;

/// <summary>Bản chiếu chỉ số điện/nước sang MongoDB.</summary>
public sealed record MeterReadingReadDocument(
    Guid Id,
    Guid TenantId,
    Guid LeaseId,
    Guid RoomId,
    Guid? RepresentativeUserId,
    int PeriodYear,
    int PeriodMonth,
    decimal ElectricityPreviousReading,
    decimal ElectricityCurrentReading,
    decimal WaterPreviousReading,
    decimal WaterCurrentReading,
    decimal ElectricityUsage,
    decimal WaterUsage,
    long ElectricityUnitPrice,
    long WaterUnitPrice,
    string? ElectricityPhotoUrl,
    string? WaterPhotoUrl,
    bool MeterReplaced,
    string? Note,
    string Status,
    DateTime CreatedAt,
    DateTime UpdatedAt,
    DateTime? SubmittedAt,
    DateTime? ConfirmedAt,
    string? DisputeReason,
    string? OwnerResponse,
    DateTime? OwnerRespondedAt)
{
    public static MeterReadingReadDocument From(
        MeterReading reading, Guid? representativeUserId) => new(
        reading.Id.Value,
        reading.TenantId.Value,
        reading.LeaseId.Value,
        reading.RoomId.Value,
        representativeUserId,
        reading.PeriodYear,
        reading.PeriodMonth,
        reading.ElectricityPreviousReading,
        reading.ElectricityCurrentReading,
        reading.WaterPreviousReading,
        reading.WaterCurrentReading,
        reading.ElectricityUsage,
        reading.WaterUsage,
        reading.ElectricityUnitPrice,
        reading.WaterUnitPrice,
        reading.ElectricityPhotoUrl,
        reading.WaterPhotoUrl,
        reading.MeterReplaced,
        reading.Note,
        reading.Status.ToString(),
        reading.CreatedAt,
        reading.UpdatedAt,
        reading.SubmittedAt,
        reading.ConfirmedAt,
        reading.DisputeReason,
        reading.OwnerResponse,
        reading.OwnerRespondedAt);
}
