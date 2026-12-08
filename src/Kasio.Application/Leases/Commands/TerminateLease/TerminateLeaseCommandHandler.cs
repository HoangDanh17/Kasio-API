using ErrorOr;
using Kasio.Application.Leases;
using Kasio.Contracts.Lease;
using Kasio.Domain.Leases;
using Kasio.Domain.Repositories;
using Kasio.Domain.Rooms;
using MediatR;

namespace Kasio.Application.Leases.Commands.TerminateLease;

public sealed class TerminateLeaseCommandHandler(
    LeaseAccess leaseAccess,
    ILeaseRepository leaseRepository,
    IRoomRepository roomRepository,
    ILeaseVersionRepository versionRepository,
    ILeaseRevisionRepository revisionRepository)
    : IRequestHandler<TerminateLeaseCommand, ErrorOr<LeaseResponse>>
{
    public async Task<ErrorOr<LeaseResponse>> Handle(
        TerminateLeaseCommand request, CancellationToken cancellationToken)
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

        var terminated = lease.Terminate(request.Reason);

        if (terminated.IsError)
            return terminated.Errors;

        var room = await roomRepository.GetByIdForTenantAsync(
            lease.RoomId, actor.TenantId, cancellationToken);

        if (room is not null)
        {
            if (room.Status == RoomStatus.Occupied)
                room.ChangeStatus(RoomStatus.Ending);

            if (room.Status == RoomStatus.Ending)
                room.ChangeStatus(RoomStatus.Vacant);
        }

        var revision = LeaseRevision.Create(
            lease.TenantId,
            lease.Id,
            lease.CurrentRevisionNo,
            "Terminated",
            latestVersion.ContentHash,
            latestVersion.ContentHash,
            latestVersion.Snapshot,
            actor.Actor.Id,
            request.Reason);

        await revisionRepository.AddAsync(revision, cancellationToken);

        return LeaseMapping.ToResponse(lease);
    }
}
