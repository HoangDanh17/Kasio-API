#pragma warning disable MA0048
#pragma warning disable MA0051
using ErrorOr;
using Kasio.Application.Common.Interfaces;
using Kasio.Application.Common.Messaging;
using Kasio.Application.Leases;
using Kasio.Contracts.ConditionReport;
using Kasio.Domain.ConditionReports;
using Kasio.Domain.Leases;
using Kasio.Domain.Repositories;
using MediatR;

namespace Kasio.Application.ConditionReports.Queries;

public sealed record GetConditionReportsQuery(
    Guid LeaseId, Guid ActorUserId) : IQuery<IReadOnlyList<ConditionReportResponse>>;

public sealed record GetConditionReportQuery(
    Guid ConditionReportId, Guid ActorUserId) : IQuery<ConditionReportResponse>;

public sealed record GetConditionReportPdfQuery(
    Guid ConditionReportId, Guid ActorUserId) : IQuery<ConditionReportPdfResult>;

public sealed record ConditionReportPdfResult(byte[] Content, string FileName);

public sealed class GetConditionReportsQueryHandler(
    LeaseAccess leaseAccess,
    IConditionReportRepository reportRepository)
    : IRequestHandler<GetConditionReportsQuery, ErrorOr<IReadOnlyList<ConditionReportResponse>>>
{
    public async Task<ErrorOr<IReadOnlyList<ConditionReportResponse>>> Handle(
        GetConditionReportsQuery request, CancellationToken cancellationToken)
    {
        var access = await leaseAccess.LoadAsync(request.ActorUserId, cancellationToken);

        if (access.IsError)
            return access.Errors;

        var reports = access.Value.IsRenter
            ? await reportRepository.GetForLeaseForRenterAsync(
                new LeaseId(request.LeaseId), access.Value.Actor.Id, cancellationToken)
            : await reportRepository.GetForLeaseForTenantAsync(
                new LeaseId(request.LeaseId), access.Value.TenantId, cancellationToken);

        return reports.Select(ConditionReportMapping.ToResponse).ToList();
    }
}

public sealed class GetConditionReportQueryHandler(
    LeaseAccess leaseAccess,
    IConditionReportRepository reportRepository)
    : IRequestHandler<GetConditionReportQuery, ErrorOr<ConditionReportResponse>>
{
    public async Task<ErrorOr<ConditionReportResponse>> Handle(
        GetConditionReportQuery request, CancellationToken cancellationToken)
    {
        var access = await leaseAccess.LoadAsync(request.ActorUserId, cancellationToken);

        if (access.IsError)
            return access.Errors;

        var report = access.Value.IsRenter
            ? await reportRepository.GetByIdForRenterAsync(
                new ConditionReportId(request.ConditionReportId),
                access.Value.Actor.Id,
                cancellationToken)
            : await reportRepository.GetByIdForTenantAsync(
                new ConditionReportId(request.ConditionReportId),
                access.Value.TenantId,
                cancellationToken);

        return report is null
            ? ConditionReportErrors.NotFound
            : ConditionReportMapping.ToResponse(report);
    }
}

public sealed class GetConditionReportPdfQueryHandler(
    LeaseAccess leaseAccess,
    IConditionReportRepository reportRepository,
    ILeaseRepository leaseRepository,
    IRoomRepository roomRepository,
    IPropertyRepository propertyRepository,
    ITenantRepository tenantRepository,
    IConditionReportPdfGenerator pdfGenerator)
    : IRequestHandler<GetConditionReportPdfQuery, ErrorOr<ConditionReportPdfResult>>
{
    public async Task<ErrorOr<ConditionReportPdfResult>> Handle(
        GetConditionReportPdfQuery request, CancellationToken cancellationToken)
    {
        var access = await leaseAccess.LoadAsync(request.ActorUserId, cancellationToken);

        if (access.IsError)
            return access.Errors;

        var actor = access.Value;

        var report = actor.IsRenter
            ? await reportRepository.GetByIdForRenterAsync(
                new ConditionReportId(request.ConditionReportId), actor.Actor.Id, cancellationToken)
            : await reportRepository.GetByIdForTenantAsync(
                new ConditionReportId(request.ConditionReportId), actor.TenantId, cancellationToken);

        if (report is null)
            return ConditionReportErrors.NotFound;

        var lease = actor.IsRenter
            ? await leaseRepository.GetByIdForRenterAsync(report.LeaseId, actor.Actor.Id, cancellationToken)
            : await leaseRepository.GetByIdForTenantAsync(report.LeaseId, actor.TenantId, cancellationToken);

        if (lease is null)
            return LeaseErrors.NotFound;

        var room = await roomRepository.GetByIdForTenantAsync(
            report.RoomId, report.TenantId, cancellationToken);

        if (room is null)
            return ConditionReportErrors.InvalidRoom;

        var property = await propertyRepository.GetByIdForTenantAsync(
            room.PropertyId, report.TenantId, cancellationToken);

        var tenant = await tenantRepository.GetByIdAsync(report.TenantId, cancellationToken);

        var model = new ConditionReportPdfModel(
            report.Id.Value.ToString(),
            tenant?.Name ?? "Kasio",
            property?.Name ?? "Cơ sở",
            room.Code,
            report.LeaseId.Value.ToString(),
            report.Type.ToString(),
            report.Status.ToString(),
            lease.RenterFullName,
            report.Note,
            report.RenterDisputeReason,
            report.UnconfirmedCheckout,
            report.CreatedAt,
            report.SubmittedAt,
            report.LockedAt,
            report.Items
                .OrderBy(item => item.SortOrder)
                .Select(item => new ConditionReportPdfItem(
                    item.Area,
                    item.Condition.ToString(),
                    item.Note,
                    item.Photos.OrderBy(photo => photo.UploadedAt).Select(photo => photo.Url).ToList()))
                .ToList());

        var pdf = pdfGenerator.Generate(model);
        var name = $"bien-ban-{report.Type.ToString().ToLowerInvariant()}-{room.Code}-{report.Id.Value:N}.pdf";

        return new ConditionReportPdfResult(pdf, name);
    }
}
