using ErrorOr;
using Kasio.Application.MeterReadings;
using Kasio.Contracts.MeterReading;
using Kasio.Domain.Leases;
using Kasio.Domain.MeterReadings;
using Kasio.Domain.Repositories;
using Kasio.Domain.Rooms;
using Kasio.Domain.Users;
using MediatR;

namespace Kasio.Application.MeterReadings.Commands.CreateMeterReading;

public sealed class CreateMeterReadingCommandHandler(
    IUserRepository userRepository,
    ILeaseRepository leaseRepository,
    IRoomRepository roomRepository,
    IMeterReadingRepository meterReadingRepository)
    : IRequestHandler<CreateMeterReadingCommand, ErrorOr<MeterReadingResponse>>
{
    public async Task<ErrorOr<MeterReadingResponse>> Handle(
        CreateMeterReadingCommand request, CancellationToken cancellationToken)
    {
        var actor = await userRepository.GetByIdAsync(
            new UserId(request.ActorUserId), cancellationToken);

        if (actor is null)
            return UserErrors.ActorNotFound;

        if (!actor.IsActive)
            return UserErrors.AccountDisabled;

        if (actor.TenantId is not { } tenantId)
            return UserErrors.NoTenant;

        var lease = await leaseRepository.GetByIdForTenantAsync(
            new LeaseId(request.LeaseId), tenantId, cancellationToken);

        if (lease is null)
            return LeaseErrors.NotFound;

        if (lease.Status is not (LeaseStatus.Active or LeaseStatus.EndingSoon))
            return MeterReadingErrors.InvalidStatusTransition;

        var room = await roomRepository.GetByIdForTenantAsync(
            lease.RoomId, tenantId, cancellationToken);

        if (room is null)
            return RoomErrors.NotFound;

        if (await meterReadingRepository.ExistsForPeriodAsync(
                lease.Id, request.PeriodYear, request.PeriodMonth, cancellationToken))
            return MeterReadingErrors.AlreadyExists;

        var created = MeterReading.Create(
            tenantId,
            lease.Id,
            room.Id,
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
            request.Note,
            actor.Id);

        if (created.IsError)
            return created.Errors;

        await meterReadingRepository.AddAsync(created.Value, cancellationToken);

        return MeterReadingMapping.ToResponse(created.Value);
    }
}
