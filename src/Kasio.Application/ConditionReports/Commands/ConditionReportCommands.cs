#pragma warning disable MA0048
#pragma warning disable MA0051
using ErrorOr;
using Kasio.Application.Common.Interfaces;
using Kasio.Application.Common.Messaging;
using Kasio.Application.Leases;
using Kasio.Contracts.ConditionReport;
using Kasio.Domain.ConditionReports;
using Kasio.Domain.Leases;
using Kasio.Domain.Notifications;
using Kasio.Domain.Repositories;
using Kasio.Domain.Tenants;
using Kasio.Domain.Users;
using MediatR;

namespace Kasio.Application.ConditionReports.Commands;

public sealed record CreateConditionReportCommand(
    Guid LeaseId,
    string Type,
    string? Note,
    IReadOnlyList<ConditionItemRequest>? Items,
    Guid ActorUserId) : ICommand<ConditionReportResponse>;

public sealed record UpdateConditionReportCommand(
    Guid ConditionReportId,
    string? Note,
    IReadOnlyList<ConditionItemRequest> Items,
    Guid ActorUserId) : ICommand<ConditionReportResponse>;

public sealed record SubmitConditionReportCommand(
    Guid ConditionReportId, Guid ActorUserId) : ICommand<ConditionReportResponse>;

public sealed record ConfirmConditionReportCommand(
    Guid ConditionReportId, Guid ActorUserId) : ICommand<ConditionReportResponse>;

public sealed record DisputeConditionReportCommand(
    Guid ConditionReportId, string? Reason, Guid ActorUserId) : ICommand<ConditionReportResponse>;

public sealed record ForceLockConditionReportCommand(
    Guid ConditionReportId, Guid ActorUserId) : ICommand<ConditionReportResponse>;

public sealed record RecordLeaseHandoverCommand(
    Guid LeaseId, Guid ActorUserId) : ICommand<Guid>;

public sealed class CreateConditionReportCommandHandler(
    LeaseAccess leaseAccess,
    ILeaseRepository leaseRepository,
    IConditionReportRepository reportRepository)
    : IRequestHandler<CreateConditionReportCommand, ErrorOr<ConditionReportResponse>>
{
    public async Task<ErrorOr<ConditionReportResponse>> Handle(
        CreateConditionReportCommand request, CancellationToken cancellationToken)
    {
        var access = await leaseAccess.LoadAsync(request.ActorUserId, cancellationToken);

        if (access.IsError)
            return access.Errors;

        if (access.Value.IsRenter)
            return Error.Forbidden("ConditionReport.Forbidden", "Chỉ Owner/Staff được tạo biên bản.");

        if (!Enum.TryParse<ConditionReportType>(request.Type, true, out var type)
            || !Enum.IsDefined(type))
            return ConditionReportErrors.InvalidType;

        var lease = await leaseRepository.GetByIdForTenantAsync(
            new LeaseId(request.LeaseId), access.Value.TenantId, cancellationToken);

        if (lease is null)
            return LeaseErrors.NotFound;

        if (lease.Status is not (LeaseStatus.Active or LeaseStatus.EndingSoon))
            return ConditionReportErrors.InvalidStatusTransition;

        if (type == ConditionReportType.CheckIn && lease.HandoverAt is not null)
            return ConditionReportErrors.InvalidStatusTransition;

        if (await reportRepository.ExistsAsync(lease.Id, type, cancellationToken))
            return ConditionReportErrors.AlreadyExists;

        var inputs = request.Items?.Select(ConditionReportMapping.ToInput).ToList();

        var created = ConditionReport.Create(
            lease.TenantId,
            lease.Id,
            lease.RoomId,
            type,
            request.Note,
            access.Value.Actor.Id,
            inputs);

        if (created.IsError)
            return created.Errors;

        await reportRepository.AddAsync(created.Value, cancellationToken);
        return ConditionReportMapping.ToResponse(created.Value);
    }
}

public sealed class UpdateConditionReportCommandHandler(
    LeaseAccess leaseAccess,
    IConditionReportRepository reportRepository)
    : IRequestHandler<UpdateConditionReportCommand, ErrorOr<ConditionReportResponse>>
{
    public async Task<ErrorOr<ConditionReportResponse>> Handle(
        UpdateConditionReportCommand request, CancellationToken cancellationToken)
    {
        var access = await leaseAccess.LoadAsync(request.ActorUserId, cancellationToken);

        if (access.IsError)
            return access.Errors;

        if (access.Value.IsRenter)
            return Error.Forbidden("ConditionReport.Forbidden", "Chỉ Owner/Staff được sửa biên bản.");

        var report = await reportRepository.GetByIdForTenantAsync(
            new ConditionReportId(request.ConditionReportId),
            access.Value.TenantId,
            cancellationToken);

        if (report is null)
            return ConditionReportErrors.NotFound;

        var changed = report.Update(
            request.Note,
            request.Items.Select(ConditionReportMapping.ToInput),
            access.Value.Actor.Id);

        return changed.IsError
            ? changed.Errors
            : ConditionReportMapping.ToResponse(report);
    }
}

public sealed class SubmitConditionReportCommandHandler(
    LeaseAccess leaseAccess,
    ILeaseRepository leaseRepository,
    IConditionReportRepository reportRepository,
    INotificationRepository notificationRepository)
    : IRequestHandler<SubmitConditionReportCommand, ErrorOr<ConditionReportResponse>>
{
    public async Task<ErrorOr<ConditionReportResponse>> Handle(
        SubmitConditionReportCommand request, CancellationToken cancellationToken)
    {
        var access = await leaseAccess.LoadAsync(request.ActorUserId, cancellationToken);

        if (access.IsError)
            return access.Errors;

        if (access.Value.IsRenter)
            return Error.Forbidden("ConditionReport.Forbidden", "Chỉ Owner/Staff được gửi biên bản.");

        var report = await reportRepository.GetByIdForTenantAsync(
            new ConditionReportId(request.ConditionReportId),
            access.Value.TenantId,
            cancellationToken);

        if (report is null)
            return ConditionReportErrors.NotFound;

        var submitted = report.Submit(access.Value.Actor.Id);

        if (submitted.IsError)
            return submitted.Errors;

        var lease = await leaseRepository.GetByIdForTenantAsync(
            report.LeaseId, report.TenantId, cancellationToken);

        if (lease?.RepresentativeUserId is { } renterId)
        {
            await notificationRepository.AddAsync(
                Notification.Create(
                    renterId,
                    report.TenantId,
                    NotificationType.ConditionReportSubmitted,
                    "Biên bản hiện trạng cần xác nhận",
                    $"{RoomLabel(report)}: biên bản {(report.Type == ConditionReportType.CheckIn ? "check-in" : "check-out")} đã được gửi.",
                    $"/renter/leases/{report.LeaseId.Value}"),
                cancellationToken);
        }

        return ConditionReportMapping.ToResponse(report);
    }

    private static string RoomLabel(ConditionReport report) => "Phòng thuê";
}

public sealed class ConfirmConditionReportCommandHandler(
    LeaseAccess leaseAccess,
    IConditionReportRepository reportRepository,
    ITenantRepository tenantRepository,
    INotificationRepository notificationRepository)
    : IRequestHandler<ConfirmConditionReportCommand, ErrorOr<ConditionReportResponse>>
{
    public async Task<ErrorOr<ConditionReportResponse>> Handle(
        ConfirmConditionReportCommand request, CancellationToken cancellationToken)
    {
        var access = await leaseAccess.LoadAsync(request.ActorUserId, cancellationToken);

        if (access.IsError)
            return access.Errors;

        if (!access.Value.IsRenter)
            return Error.Forbidden("ConditionReport.Forbidden", "Chỉ Renter được xác nhận biên bản.");

        var report = await reportRepository.GetByIdForRenterAsync(
            new ConditionReportId(request.ConditionReportId),
            access.Value.Actor.Id,
            cancellationToken);

        if (report is null)
            return ConditionReportErrors.NotFound;

        var confirmed = report.ConfirmByRenter();

        if (confirmed.IsError)
            return confirmed.Errors;

        await NotifyOwnerAsync(report, "Renter đã xác nhận biên bản", cancellationToken);
        return ConditionReportMapping.ToResponse(report);
    }

    private async Task NotifyOwnerAsync(
        ConditionReport report, string title, CancellationToken cancellationToken)
    {
        var tenant = await tenantRepository.GetByIdAsync(report.TenantId, cancellationToken);

        if (tenant?.OwnerUserId is { } ownerId)
        {
            await notificationRepository.AddAsync(
                Notification.Create(
                    ownerId,
                    report.TenantId,
                    NotificationType.ConditionReportConfirmed,
                    title,
                    $"Biên bản {(report.Type == ConditionReportType.CheckIn ? "check-in" : "check-out")} đã được Renter xác nhận.",
                    $"/owner/leases/{report.LeaseId.Value}"),
                cancellationToken);
        }
    }
}

public sealed class DisputeConditionReportCommandHandler(
    LeaseAccess leaseAccess,
    IConditionReportRepository reportRepository,
    ITenantRepository tenantRepository,
    INotificationRepository notificationRepository)
    : IRequestHandler<DisputeConditionReportCommand, ErrorOr<ConditionReportResponse>>
{
    public async Task<ErrorOr<ConditionReportResponse>> Handle(
        DisputeConditionReportCommand request, CancellationToken cancellationToken)
    {
        var access = await leaseAccess.LoadAsync(request.ActorUserId, cancellationToken);

        if (access.IsError)
            return access.Errors;

        if (!access.Value.IsRenter)
            return Error.Forbidden("ConditionReport.Forbidden", "Chỉ Renter được phản hồi biên bản.");

        var report = await reportRepository.GetByIdForRenterAsync(
            new ConditionReportId(request.ConditionReportId),
            access.Value.Actor.Id,
            cancellationToken);

        if (report is null)
            return ConditionReportErrors.NotFound;

        var disputed = report.Dispute(request.Reason);

        if (disputed.IsError)
            return disputed.Errors;

        var tenant = await tenantRepository.GetByIdAsync(report.TenantId, cancellationToken);

        if (tenant?.OwnerUserId is { } ownerId)
        {
            await notificationRepository.AddAsync(
                Notification.Create(
                    ownerId,
                    report.TenantId,
                    NotificationType.ConditionReportDisputed,
                    "Renter phản hồi biên bản",
                    $"Biên bản {(report.Type == ConditionReportType.CheckIn ? "check-in" : "check-out")} cần Owner xem lại.",
                    $"/owner/leases/{report.LeaseId.Value}"),
                cancellationToken);
        }

        return ConditionReportMapping.ToResponse(report);
    }
}

public sealed class ForceLockConditionReportCommandHandler(
    LeaseAccess leaseAccess,
    ILeaseRepository leaseRepository,
    IConditionReportRepository reportRepository,
    INotificationRepository notificationRepository)
    : IRequestHandler<ForceLockConditionReportCommand, ErrorOr<ConditionReportResponse>>
{
    public async Task<ErrorOr<ConditionReportResponse>> Handle(
        ForceLockConditionReportCommand request, CancellationToken cancellationToken)
    {
        var access = await leaseAccess.LoadAsync(request.ActorUserId, cancellationToken);

        if (access.IsError)
            return access.Errors;

        if (access.Value.IsRenter)
            return Error.Forbidden("ConditionReport.Forbidden", "Chỉ Owner/Staff được chốt biên bản.");

        var report = await reportRepository.GetByIdForTenantAsync(
            new ConditionReportId(request.ConditionReportId),
            access.Value.TenantId,
            cancellationToken);

        if (report is null)
            return ConditionReportErrors.NotFound;

        var locked = report.ForceLockCheckout(DateTime.UtcNow);

        if (locked.IsError)
            return locked.Errors;

        var lease = await leaseRepository.GetByIdForTenantAsync(
            report.LeaseId, report.TenantId, cancellationToken);

        if (lease?.RepresentativeUserId is { } renterId)
        {
            await notificationRepository.AddAsync(
                Notification.Create(
                    renterId,
                    report.TenantId,
                    NotificationType.ConditionReportLocked,
                    "Biên bản check-out đã được chốt",
                    "Owner đã chốt biên bản check-out sau 72 giờ không có phản hồi.",
                    $"/renter/leases/{report.LeaseId.Value}"),
                cancellationToken);
        }

        return ConditionReportMapping.ToResponse(report);
    }
}

public sealed class RecordLeaseHandoverCommandHandler(
    LeaseAccess leaseAccess,
    ILeaseRepository leaseRepository,
    IConditionReportRepository reportRepository)
    : IRequestHandler<RecordLeaseHandoverCommand, ErrorOr<Guid>>
{
    public async Task<ErrorOr<Guid>> Handle(
        RecordLeaseHandoverCommand request, CancellationToken cancellationToken)
    {
        var access = await leaseAccess.LoadAsync(request.ActorUserId, cancellationToken);

        if (access.IsError)
            return access.Errors;

        if (access.Value.IsRenter)
            return Error.Forbidden("Lease.Forbidden", "Chỉ Owner/Staff được ghi nhận bàn giao.");

        var lease = await leaseRepository.GetByIdForTenantAsync(
            new LeaseId(request.LeaseId), access.Value.TenantId, cancellationToken);

        if (lease is null)
            return LeaseErrors.NotFound;

        var reports = await reportRepository.GetForLeaseForTenantAsync(
            lease.Id, lease.TenantId, cancellationToken);

        var checkIn = reports.FirstOrDefault(report => report.Type == ConditionReportType.CheckIn);

        if (checkIn is null || checkIn.Status == ConditionReportStatus.Draft)
            return ConditionReportErrors.CheckInRequired;

        var handover = lease.MarkHandover();

        return handover.IsError ? handover.Errors : lease.Id.Value;
    }
}
