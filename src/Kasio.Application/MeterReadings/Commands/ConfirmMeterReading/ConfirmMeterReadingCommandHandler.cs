using ErrorOr;
using Kasio.Application.MeterReadings;
using Kasio.Contracts.MeterReading;
using Kasio.Domain.MeterReadings;
using Kasio.Domain.Repositories;
using Kasio.Domain.Users;
using MediatR;

namespace Kasio.Application.MeterReadings.Commands.ConfirmMeterReading;

public sealed class ConfirmMeterReadingCommandHandler(IMeterReadingRepository meterReadingRepository)
    : IRequestHandler<ConfirmMeterReadingCommand, ErrorOr<MeterReadingResponse>>
{
    public async Task<ErrorOr<MeterReadingResponse>> Handle(
        ConfirmMeterReadingCommand request, CancellationToken cancellationToken)
    {
        var reading = await meterReadingRepository.GetByIdForRenterAsync(
            new MeterReadingId(request.MeterReadingId),
            new UserId(request.RenterUserId),
            cancellationToken);

        if (reading is null)
            return MeterReadingErrors.NotFound;

        var confirmed = reading.ConfirmByRenter();

        if (confirmed.IsError)
            return confirmed.Errors;

        return MeterReadingMapping.ToResponse(reading);
    }
}
