using ErrorOr;
using Kasio.Application.Leases;
using Kasio.Contracts.Lease;
using Kasio.Domain.Leases;
using Kasio.Domain.Repositories;
using Kasio.Domain.Rooms;
using MediatR;

namespace Kasio.Application.Leases.Commands.CancelLease;

public sealed class CancelLeaseCommandHandler(
    LeaseAccess leaseAccess,
    ILeaseRepository leaseRepository,
    ILeaseVersionRepository versionRepository,
    ILeaseRevisionRepository revisionRepository,
    IRoomRepository roomRepository)
    : IRequestHandler<CancelLeaseCommand, ErrorOr<LeaseResponse>>
{
    public async Task<ErrorOr<LeaseResponse>> Handle(
        CancelLeaseCommand request, CancellationToken cancellationToken)
    {
        var access = await leaseAccess.LoadAsync(request.ActorUserId, cancellationToken);

        if (access.IsError)
            return access.Errors;

        var actor = access.Value;
        var lease = await leaseRepository.GetByIdForTenantAsync(
            new LeaseId(request.LeaseId), actor.TenantId, cancellationToken);

        if (lease is null)
            return LeaseErrors.NotFound;

        var latestVersion = await versionRepository.GetLatestForLeaseAsync(
            lease.Id, cancellationToken);

        if (latestVersion is null)
            return LeaseErrors.VersionNotFound;

        var cancelled = lease.Cancel(request.Reason);

        if (cancelled.IsError)
            return cancelled.Errors;

        var revision = LeaseRevision.Create(
            lease.TenantId,
            lease.Id,
            lease.CurrentRevisionNo,
            "Cancelled",
            latestVersion.ContentHash,
            latestVersion.ContentHash,
            latestVersion.Snapshot,
            actor.Actor.Id,
            request.Reason);

        await revisionRepository.AddAsync(revision, cancellationToken);

        var room = await roomRepository.GetByIdForTenantAsync(
            lease.RoomId, actor.TenantId, cancellationToken);

        if (room is { Status: RoomStatus.Reserved })
        {
            var released = room.ChangeStatus(RoomStatus.Vacant);

            if (released.IsError)
                return released.Errors;
        }

        return LeaseMapping.ToResponse(lease);
    }
}
