using Kasio.Contracts.MeterReading;
using Kasio.Domain.MeterReadings;

namespace Kasio.Application.MeterReadings;

internal static class MeterReadingMapping
{
    public static MeterReadingResponse ToResponse(MeterReading reading) => new(
        reading.Id.Value,
        reading.TenantId.Value,
        reading.LeaseId.Value,
        reading.RoomId.Value,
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
