using Kasio.Application.Common.Messaging;
using Kasio.Contracts.MeterReading;

namespace Kasio.Application.MeterReadings.Commands.ConfirmMeterReading;

public sealed record ConfirmMeterReadingCommand(
    Guid MeterReadingId, Guid RenterUserId) : ICommand<MeterReadingResponse>;
