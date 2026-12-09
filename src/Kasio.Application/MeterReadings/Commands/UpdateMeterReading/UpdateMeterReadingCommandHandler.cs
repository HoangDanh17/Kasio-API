using ErrorOr;
using Kasio.Application.MeterReadings;
using Kasio.Contracts.MeterReading;
using Kasio.Domain.MeterReadings;
using Kasio.Domain.Repositories;
using Kasio.Domain.Users;
using MediatR;

namespace Kasio.Application.MeterReadings.Commands.UpdateMeterReading;

public sealed class UpdateMeterReadingCommandHandler(
    IUserRepository userRepository,
    IMeterReadingRepository meterReadingRepository)
    : IRequestHandler<UpdateMeterReadingCommand, ErrorOr<MeterReadingResponse>>
{
    public async Task<ErrorOr<MeterReadingResponse>> Handle(
        UpdateMeterReadingCommand request, CancellationToken cancellationToken)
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

        var updated = reading.Update(
            request.PeriodYear,
            request.PeriodMonth,
            request.ElectricityPreviousReading,
            request.ElectricityCurrentReading,
            request.WaterPreviousReading,
            request.WaterCurrentReading,
            request.ElectricityUnitPrice,
            request.WaterUnitPrice,
            request.ElectricityPhotoUrl,
            request.WaterPhotoUrl,
            request.MeterReplaced,
            request.Note);

        if (updated.IsError)
            return updated.Errors;

        return MeterReadingMapping.ToResponse(reading);
    }
}
