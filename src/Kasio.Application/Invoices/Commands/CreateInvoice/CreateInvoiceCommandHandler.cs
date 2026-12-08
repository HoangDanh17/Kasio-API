#pragma warning disable MA0051
using ErrorOr;
using Kasio.Application.Invoices;
using Kasio.Contracts.Invoice;
using Kasio.Domain.Invoices;
using Kasio.Domain.Leases;
using Kasio.Domain.Repositories;
using Kasio.Domain.Roles;
using Kasio.Domain.Rooms;
using Kasio.Domain.Users;
using MediatR;

namespace Kasio.Application.Invoices.Commands.CreateInvoice;

public sealed class CreateInvoiceCommandHandler(
    IUserRepository userRepository,
    IRoleRepository roleRepository,
    ILeaseRepository leaseRepository,
    IRoomRepository roomRepository,
    IInvoiceRepository invoiceRepository)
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

        var actorRole = await roleRepository.GetByIdAsync(actor.RoleId, cancellationToken);

        if (actorRole is null)
            return RoleErrors.NotFound;

        var lease = await leaseRepository.GetByIdForTenantAsync(
            new LeaseId(request.LeaseId), tenantId, cancellationToken);

        if (lease is null)
            return LeaseErrors.NotFound;

        if (lease.Status is not (LeaseStatus.Active or LeaseStatus.EndingSoon))
            return InvoiceErrors.InvalidStatusTransition;

        var room = await roomRepository.GetByIdForTenantAsync(
            lease.RoomId, tenantId, cancellationToken);

        if (room is null)
            return RoomErrors.NotFound;

        if (await invoiceRepository.ExistsForPeriodAsync(
                lease.Id, request.PeriodYear, request.PeriodMonth, cancellationToken))
            return InvoiceErrors.AlreadyExists;

        var electricityUsage = UsageFromReadings(
            request.ElectricityPreviousReading,
            request.ElectricityCurrentReading,
            request.ElectricityUsage);
        var waterUsage = UsageFromReadings(
            request.WaterPreviousReading,
            request.WaterCurrentReading,
            request.WaterUsage);

        var electricity = CalculateAmount(
            electricityUsage, request.ElectricityUnitPrice, request.Electricity);
        var water = CalculateAmount(
            waterUsage, request.WaterUnitPrice, request.Water);

        var created = Invoice.Create(
            tenantId,
            lease.Id,
            room.Id,
            room.Code,
            lease.RenterFullName,
            request.PeriodYear,
            request.PeriodMonth,
            request.RoomRent,
            electricity,
            water,
            request.ServiceFee,
            request.OtherFee,
            request.DueDate,
            request.Note,
            electricityUsage,
            waterUsage,
            request.ElectricityUnitPrice,
            request.WaterUnitPrice,
            request.ElectricityPreviousReading,
            request.ElectricityCurrentReading,
            request.WaterPreviousReading,
            request.WaterCurrentReading);

        if (created.IsError)
            return created.Errors;

        await invoiceRepository.AddAsync(created.Value, cancellationToken);

        return InvoiceMapping.ToResponse(created.Value);
    }

    private static decimal UsageFromReadings(
        decimal previous, decimal current, decimal fallback)
    {
        if (current == 0 && previous == 0)
            return fallback;

        return current >= previous ? current - previous : fallback;
    }

    private static long CalculateAmount(decimal usage, long unitPrice, long fallback) =>
        usage > 0 && unitPrice > 0
            ? (long)Math.Round(usage * unitPrice, MidpointRounding.AwayFromZero)
            : fallback;
}
