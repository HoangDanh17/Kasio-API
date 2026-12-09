#pragma warning disable MA0051
using ErrorOr;
using Kasio.Application.Invoices;
using Kasio.Contracts.Invoice;
using Kasio.Domain.Invoices;
using Kasio.Domain.Leases;
using Kasio.Domain.MeterReadings;
using Kasio.Domain.Repositories;
using Kasio.Domain.Rooms;
using Kasio.Domain.Users;
using MediatR;

namespace Kasio.Application.Invoices.Commands.CreateInvoice;

public sealed class CreateInvoiceCommandHandler(
    IUserRepository userRepository,
    ILeaseRepository leaseRepository,
    IRoomRepository roomRepository,
    IInvoiceRepository invoiceRepository,
    IMeterReadingRepository meterReadingRepository)
    : IRequestHandler<CreateInvoiceCommand, ErrorOr<InvoiceResponse>>
{
    public async Task<ErrorOr<InvoiceResponse>> Handle(
        CreateInvoiceCommand request, CancellationToken cancellationToken)
    {
        var actor = await userRepository.GetByIdAsync(new UserId(request.ActorUserId), cancellationToken);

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
            return InvoiceErrors.InvalidStatusTransition;

        var reading = await meterReadingRepository.GetByIdForTenantAsync(
            new MeterReadingId(request.MeterReadingId), tenantId, cancellationToken);

        if (reading is null)
            return MeterReadingErrors.NotFound;

        if (reading.LeaseId != lease.Id)
            return MeterReadingErrors.InvalidLease;

        var room = await roomRepository.GetByIdForTenantAsync(
            lease.RoomId, tenantId, cancellationToken);

        if (room is null)
            return RoomErrors.NotFound;

        if (reading.RoomId != room.Id)
            return MeterReadingErrors.InvalidRoom;

        var now = DateTime.UtcNow;

        if (!reading.CanIssueInvoice(now))
            return MeterReadingErrors.NotReadyForInvoice;

        if (await invoiceRepository.ExistsForPeriodAsync(
                lease.Id, reading.PeriodYear, reading.PeriodMonth, cancellationToken))
            return InvoiceErrors.AlreadyExists;

        var electricity = CalculateAmount(
            reading.ElectricityUsage, reading.ElectricityUnitPrice);
        var water = CalculateAmount(reading.WaterUsage, reading.WaterUnitPrice);

        var created = Invoice.Create(
            tenantId,
            lease.Id,
            room.Id,
            room.Code,
            lease.RenterFullName,
            reading.PeriodYear,
            reading.PeriodMonth,
            request.RoomRent,
            electricity,
            water,
            request.ServiceFee,
            request.OtherFee,
            request.DueDate,
            request.Note,
            reading.ElectricityUsage,
            reading.WaterUsage,
            reading.ElectricityUnitPrice,
            reading.WaterUnitPrice,
            reading.ElectricityPreviousReading,
            reading.ElectricityCurrentReading,
            reading.WaterPreviousReading,
            reading.WaterCurrentReading,
            reading.Id,
            reading.IsUnconfirmedForInvoice(now));

        if (created.IsError)
            return created.Errors;

        await invoiceRepository.AddAsync(created.Value, cancellationToken);

        return InvoiceMapping.ToResponse(created.Value);
    }

    private static long CalculateAmount(decimal usage, long unitPrice) =>
        usage > 0 && unitPrice > 0
            ? (long)Math.Round(usage * unitPrice, MidpointRounding.AwayFromZero)
            : 0;
}
