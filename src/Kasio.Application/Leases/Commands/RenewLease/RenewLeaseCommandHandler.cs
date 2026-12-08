using ErrorOr;
using Kasio.Application.Leases;
using Kasio.Contracts.Lease;
using Kasio.Domain.Leases;
using Kasio.Domain.Properties;
using Kasio.Domain.Repositories;
using Kasio.Domain.Rooms;
using Kasio.Domain.Tenants;
using MediatR;

namespace Kasio.Application.Leases.Commands.RenewLease;

public sealed class RenewLeaseCommandHandler(
    LeaseAccess leaseAccess,
    ITenantRepository tenantRepository,
    ILeaseRepository leaseRepository,
    ILeaseTemplateRepository templateRepository,
    IRoomRepository roomRepository,
    IPropertyRepository propertyRepository,
    ILeaseVersionRepository versionRepository,
    ILeaseRevisionRepository revisionRepository,
    LeaseDocument leaseDocument)
    : IRequestHandler<RenewLeaseCommand, ErrorOr<LeaseResponse>>
{
    private sealed record RenewContext(
        Tenant Tenant,
        Lease Lease,
        LeaseVersion PreviousVersion,
        LeaseTemplate Template,
        Room Room,
        Property Property);

    public async Task<ErrorOr<LeaseResponse>> Handle(
        RenewLeaseCommand request, CancellationToken cancellationToken)
    {
        var access = await leaseAccess.LoadAsync(request.ActorUserId, cancellationToken);

        if (access.IsError)
            return access.Errors;

        var context = await LoadContextAsync(request.LeaseId, access.Value, cancellationToken);

        if (context.IsError)
            return context.Errors;

        var value = context.Value;
        var renewed = value.Lease.Renew(request.EndDate, request.Rent, request.Reason);

        if (renewed.IsError)
            return renewed.Errors;

        var document = await leaseDocument.CreateAsync(
            value.Lease, value.Template, value.Tenant.Name,
            value.Property.Name, value.Room.Code, cancellationToken);

        var version = LeaseVersion.Create(
            value.Lease.TenantId,
            value.Lease.Id,
            value.Template.Id,
            value.Template.Version,
            value.Lease.CurrentRevisionNo,
            "Renewed",
            request.Reason,
            document.ContentHash,
            document.Snapshot,
            document.PdfObjectKey,
            document.PdfHash,
            access.Value.Actor.Id);

        var revision = LeaseRevision.Create(
            value.Lease.TenantId,
            value.Lease.Id,
            value.Lease.CurrentRevisionNo,
            "Renewed",
            value.PreviousVersion.ContentHash,
            document.ContentHash,
            document.Snapshot,
            access.Value.Actor.Id,
            request.Reason);

        await versionRepository.AddAsync(version, cancellationToken);
        await revisionRepository.AddAsync(revision, cancellationToken);

        return LeaseMapping.ToResponse(value.Lease);
    }

    private async Task<ErrorOr<RenewContext>> LoadContextAsync(
        Guid leaseId, LeaseActor actor, CancellationToken cancellationToken)
    {
        var tenant = await tenantRepository.GetByIdAsync(actor.TenantId, cancellationToken);

        if (tenant is null)
            return TenantErrors.NotFound;

        if (tenant.Status != TenantStatus.Active)
            return TenantErrors.Suspended;

        var lease = await leaseRepository.GetByIdForTenantAsync(
            new LeaseId(leaseId), actor.TenantId, cancellationToken);

        if (lease is null)
            return LeaseErrors.NotFound;

        var previousVersion = await versionRepository.GetLatestForLeaseAsync(
            lease.Id, cancellationToken);

        if (previousVersion is null)
            return LeaseErrors.VersionNotFound;

        var template = await templateRepository.GetByIdAsync(lease.TemplateId, cancellationToken);

        if (template is null)
            return LeaseTemplateErrors.NotFound;

        var room = await roomRepository.GetByIdForTenantAsync(
            lease.RoomId, actor.TenantId, cancellationToken);

        if (room is null)
            return RoomErrors.NotFound;

        var property = await propertyRepository.GetByIdForTenantAsync(
            room.PropertyId, actor.TenantId, cancellationToken);

        if (property is null)
            return PropertyErrors.NotFound;

        return new RenewContext(tenant, lease, previousVersion, template, room, property);
    }
}
