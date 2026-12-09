using Kasio.Application.Common.ReadModels;
using Kasio.Contracts.MeterReading;
using Kasio.Infrastructure.Persistence.ReadModel.Documents;

namespace Kasio.Infrastructure.Persistence.ReadModel.Mapping;

internal static class MeterReadingDocumentMapping
{
    public static MeterReadingMongoDocument ToDocument(MeterReadingReadDocument source) => new()
    {
        Id = source.Id,
        TenantId = source.TenantId,
        LeaseId = source.LeaseId,
        RoomId = source.RoomId,
        RepresentativeUserId = source.RepresentativeUserId,
        PeriodYear = source.PeriodYear,
        PeriodMonth = source.PeriodMonth,
        ElectricityPreviousReading = source.ElectricityPreviousReading,
        ElectricityCurrentReading = source.ElectricityCurrentReading,
        WaterPreviousReading = source.WaterPreviousReading,
        WaterCurrentReading = source.WaterCurrentReading,
        ElectricityUsage = source.ElectricityUsage,
        WaterUsage = source.WaterUsage,
        ElectricityUnitPrice = source.ElectricityUnitPrice,
        WaterUnitPrice = source.WaterUnitPrice,
        ElectricityPhotoUrl = source.ElectricityPhotoUrl,
        WaterPhotoUrl = source.WaterPhotoUrl,
        MeterReplaced = source.MeterReplaced,
        Note = source.Note,
        Status = source.Status,
        CreatedAt = source.CreatedAt,
        UpdatedAt = source.UpdatedAt,
        SubmittedAt = source.SubmittedAt,
        ConfirmedAt = source.ConfirmedAt,
        DisputeReason = source.DisputeReason,
        OwnerResponse = source.OwnerResponse,
        OwnerRespondedAt = source.OwnerRespondedAt,
    };

    public static MeterReadingResponse ToResponse(MeterReadingMongoDocument source) => new(
        source.Id,
        source.TenantId,
        source.LeaseId,
        source.RoomId,
        source.PeriodYear,
        source.PeriodMonth,
        source.ElectricityPreviousReading,
        source.ElectricityCurrentReading,
        source.WaterPreviousReading,
        source.WaterCurrentReading,
        source.ElectricityUsage,
        source.WaterUsage,
        source.ElectricityUnitPrice,
        source.WaterUnitPrice,
        source.ElectricityPhotoUrl,
        source.WaterPhotoUrl,
        source.MeterReplaced,
        source.Note,
        source.Status,
        source.CreatedAt,
        source.UpdatedAt,
        source.SubmittedAt,
        source.ConfirmedAt,
        source.DisputeReason,
        source.OwnerResponse,
        source.OwnerRespondedAt);
}
