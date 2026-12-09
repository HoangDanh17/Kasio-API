using Kasio.Application.Common.Messaging;
using Kasio.Contracts.MeterReading;

namespace Kasio.Application.MeterReadings.Commands.SubmitMeterReading;

public sealed record SubmitMeterReadingCommand(
    Guid MeterReadingId, Guid ActorUserId) : ICommand<MeterReadingResponse>;
