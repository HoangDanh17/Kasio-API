using ErrorOr;
using Kasio.Application.MeterReadings;
using Kasio.Contracts.MeterReading;
using Kasio.Domain.MeterReadings;
using Kasio.Domain.Repositories;
using Kasio.Domain.Users;
using MediatR;

namespace Kasio.Application.MeterReadings.Commands.SubmitMeterReading;

public sealed class SubmitMeterReadingCommandHandler(
    IUserRepository userRepository,
    IMeterReadingRepository meterReadingRepository)
    : IRequestHandler<SubmitMeterReadingCommand, ErrorOr<MeterReadingResponse>>
{
    public async Task<ErrorOr<MeterReadingResponse>> Handle(
        SubmitMeterReadingCommand request, CancellationToken cancellationToken)
    {
        var actor = await userRepository.GetByIdAsync(
            new UserId(request.ActorUserId), cancellationToken);

        if (actor is null)
            return UserErrors.ActorNotFound;

        if (!actor.IsActive)
            return UserErrors.AccountDisabled;

        if (actor.TenantId is not { } tenantId)
            return UserErrors.NoTenant;

        var reading = await meterReadingRepository.GetByIdForTenantAsync(
            new MeterReadingId(request.MeterReadingId), tenantId, cancellationToken);

        if (reading is null)
            return MeterReadingErrors.NotFound;

        var submitted = reading.Submit();

        if (submitted.IsError)
            return submitted.Errors;

        return MeterReadingMapping.ToResponse(reading);
    }
}
