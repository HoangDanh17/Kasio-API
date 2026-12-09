using ErrorOr;
using Kasio.Application.MeterReadings;
using Kasio.Contracts.MeterReading;
using Kasio.Domain.MeterReadings;
using Kasio.Domain.Repositories;
using Kasio.Domain.Users;
using MediatR;

namespace Kasio.Application.MeterReadings.Commands.DisputeMeterReading;

public sealed class DisputeMeterReadingCommandHandler(IMeterReadingRepository meterReadingRepository)
    : IRequestHandler<DisputeMeterReadingCommand, ErrorOr<MeterReadingResponse>>
{
    public async Task<ErrorOr<MeterReadingResponse>> Handle(
        DisputeMeterReadingCommand request, CancellationToken cancellationToken)
    {
        var reading = await meterReadingRepository.GetByIdForRenterAsync(
            new MeterReadingId(request.MeterReadingId),
            new UserId(request.RenterUserId),
            cancellationToken);

        if (reading is null)
            return MeterReadingErrors.NotFound;

        var disputed = reading.Dispute(request.Reason);

        if (disputed.IsError)
            return disputed.Errors;

        return MeterReadingMapping.ToResponse(reading);
    }
}
