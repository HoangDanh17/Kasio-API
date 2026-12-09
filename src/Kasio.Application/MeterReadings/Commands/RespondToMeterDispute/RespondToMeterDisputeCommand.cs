using Kasio.Application.Common.Messaging;
using Kasio.Contracts.MeterReading;

namespace Kasio.Application.MeterReadings.Commands.RespondToMeterDispute;

public sealed record RespondToMeterDisputeCommand(
    Guid MeterReadingId, Guid ActorUserId, string Response) : ICommand<MeterReadingResponse>;
