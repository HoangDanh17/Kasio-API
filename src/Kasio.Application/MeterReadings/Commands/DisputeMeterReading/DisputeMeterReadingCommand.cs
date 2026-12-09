using Kasio.Application.Common.Messaging;
using Kasio.Contracts.MeterReading;

namespace Kasio.Application.MeterReadings.Commands.DisputeMeterReading;

public sealed record DisputeMeterReadingCommand(
    Guid MeterReadingId, Guid RenterUserId, string Reason) : ICommand<MeterReadingResponse>;
