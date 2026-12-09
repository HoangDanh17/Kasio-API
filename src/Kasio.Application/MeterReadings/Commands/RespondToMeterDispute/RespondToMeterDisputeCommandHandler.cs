using ErrorOr;
using Kasio.Application.MeterReadings;
using Kasio.Contracts.MeterReading;
using Kasio.Domain.MeterReadings;
using Kasio.Domain.Repositories;
using Kasio.Domain.Users;
using MediatR;

namespace Kasio.Application.MeterReadings.Commands.RespondToMeterDispute;

public sealed class RespondToMeterDisputeCommandHandler(
    IUserRepository userRepository,
    IMeterReadingRepository meterReadingRepository)
    : IRequestHandler<RespondToMeterDisputeCommand, ErrorOr<MeterReadingResponse>>
{
    public async Task<ErrorOr<MeterReadingResponse>> Handle(
        RespondToMeterDisputeCommand request, CancellationToken cancellationToken)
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

        var responded = reading.RespondToDispute(request.Response);

        if (responded.IsError)
            return responded.Errors;

        return MeterReadingMapping.ToResponse(reading);
    }
}
