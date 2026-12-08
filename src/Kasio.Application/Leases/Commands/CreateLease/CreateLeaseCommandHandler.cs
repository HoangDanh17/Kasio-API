using ErrorOr;
using Kasio.Application.Common.Emails;
using Kasio.Application.Common.Interfaces;
using Kasio.Application.Leases;
using Kasio.Contracts.Lease;
using Kasio.Domain.Leases;
using Kasio.Domain.Properties;
using Kasio.Domain.Repositories;
using Kasio.Domain.Rooms;
using Kasio.Domain.Tenants;
using MediatR;
using Microsoft.Extensions.Options;

namespace Kasio.Application.Leases.Commands.CreateLease;

public sealed class CreateLeaseCommandHandler(
    LeaseAccess leaseAccess,
    ITenantRepository tenantRepository,
    IPropertyRepository propertyRepository,
    IRoomRepository roomRepository,
    ILeaseTemplateRepository templateRepository,
    ILeaseRepository leaseRepository,
    ILeaseVersionRepository versionRepository,
    ILeaseRevisionRepository revisionRepository,
    LeaseDocument leaseDocument,
    IEmailSender emailSender,
    IOptions<LeaseOptions> options)
    : IRequestHandler<CreateLeaseCommand, ErrorOr<LeaseResponse>>
{
    public async Task<ErrorOr<LeaseResponse>> Handle(
        CreateLeaseCommand request, CancellationToken cancellationToken)
    {
        var access = await leaseAccess.LoadAsync(request.ActorUserId, cancellationToken);

        if (access.IsError)
            return access.Errors;

        var context = await LoadContextAsync(
            request.RoomId, request.TemplateId, access.Value, cancellationToken);

        if (context.IsError)
            return context.Errors;

        var (tenant, room, property, template) = context.Value;

        var created = Lease.Create(
            access.Value.TenantId,
            room.Id,
            request.RenterFullName,
            request.RenterEmail,
            request.RenterPhone,
            request.RenterAddress,
            request.RenterGender,
            request.RenterDob,
            request.StartDate,
            request.EndDate,
            request.Rent,
            request.Deposit,
            request.BillingCycle,
            request.PaymentDueDay,
            template.Id,
            template.Version);

        if (created.IsError)
            return created.Errors;

        var lease = created.Value;
        var token = LeaseInvitationToken.Create();
        lease.SetInvitation(
            token.Hash,
            DateTime.UtcNow.AddDays(options.Value.InvitationExpiryDays));

        var document = await leaseDocument.CreateAsync(
            lease, template, tenant.Name, property.Name, room.Code, cancellationToken);

        var version = LeaseVersion.Create(
            lease.TenantId, lease.Id, template.Id, template.Version, 1,
            "Created", null, document.ContentHash, document.Snapshot,
            document.PdfObjectKey, document.PdfHash, access.Value.Actor.Id);

        var revision = LeaseRevision.Create(
            lease.TenantId, lease.Id, 1, "Created", null,
            document.ContentHash, document.Snapshot, access.Value.Actor.Id, null);

        await leaseRepository.AddAsync(lease, cancellationToken);
        await versionRepository.AddAsync(version, cancellationToken);
        await revisionRepository.AddAsync(revision, cancellationToken);

        await SendInvitationAsync(lease, tenant.Name, property.Name, room.Code, token.Raw, cancellationToken);

        return LeaseMapping.ToResponse(lease);
    }

    private async Task<ErrorOr<(Tenant Tenant, Room Room, Property Property, LeaseTemplate Template)>>
        LoadContextAsync(
            Guid roomId, Guid templateId, LeaseActor actor, CancellationToken cancellationToken)
    {
        var tenant = await tenantRepository.GetByIdAsync(actor.TenantId, cancellationToken);

        if (tenant is null)
            return TenantErrors.NotFound;

        if (tenant.Status != TenantStatus.Active)
            return TenantErrors.Suspended;

        var room = await roomRepository.GetByIdForTenantAsync(
            new RoomId(roomId), actor.TenantId, cancellationToken);

        if (room is null)
            return RoomErrors.NotFound;

        if (room.Status != RoomStatus.Vacant)
            return LeaseErrors.RoomNotVacant;

        if (await leaseRepository.HasActiveForRoomAsync(room.Id, cancellationToken))
            return LeaseErrors.RoomNotVacant;

        var template = await templateRepository.GetByIdAsync(
            new LeaseTemplateId(templateId), cancellationToken);

        if (template is null)
            return LeaseTemplateErrors.NotFound;

        if (template.Status != LeaseTemplateStatus.Published)
            return LeaseErrors.TemplateNotPublished;

        if (template.Scope == LeaseTemplateScope.Tenant && template.TenantId != actor.TenantId)
            return LeaseTemplateErrors.NotFound;

        var property = await propertyRepository.GetByIdForTenantAsync(
            room.PropertyId, actor.TenantId, cancellationToken);

        if (property is null)
            return PropertyErrors.NotFound;

        var reserved = room.ChangeStatus(RoomStatus.Reserved);

        if (reserved.IsError)
            return reserved.Errors;

        return (tenant, room, property, template);
    }

    private async Task SendInvitationAsync(
        Lease lease,
        string tenantName,
        string propertyName,
        string roomCode,
        string token,
        CancellationToken cancellationToken)
    {
        var link = BuildConfirmLink(token);
        var message = LeaseInvitationEmail.Build(
            lease,
            tenantName,
            propertyName,
            roomCode,
            link,
            options.Value.InvitationExpiryDays);

        await emailSender.SendAsync(
            lease.RenterEmail, message.Subject, message.HtmlBody, cancellationToken);
    }

    private string BuildConfirmLink(string token)
    {
        var baseUrl = options.Value.FrontendBaseUrl.TrimEnd('/');
        var path = options.Value.ConfirmPath.StartsWith('/')
            ? options.Value.ConfirmPath
            : "/" + options.Value.ConfirmPath;

        return $"{baseUrl}{path}?token={Uri.EscapeDataString(token)}";
    }
}
