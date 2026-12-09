using Kasio.Application.Common.Messaging;
using Kasio.Contracts.MeterReading;

namespace Kasio.Application.MeterReadings.Commands.UpdateMeterReading;

public sealed record UpdateMeterReadingCommand(
    Guid MeterReadingId,
    int PeriodYear,
    int PeriodMonth,
    decimal ElectricityPreviousReading,
    decimal ElectricityCurrentReading,
    decimal WaterPreviousReading,
    decimal WaterCurrentReading,
    long ElectricityUnitPrice,
    long WaterUnitPrice,
    string? ElectricityPhotoUrl,
    string? WaterPhotoUrl,
    bool MeterReplaced,
    string? Note,
    Guid ActorUserId) : ICommand<MeterReadingResponse>;
