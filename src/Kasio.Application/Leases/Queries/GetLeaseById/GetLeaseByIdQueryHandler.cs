using ErrorOr;
using Kasio.Application.Leases;
using Kasio.Contracts.Lease;
using Kasio.Domain.Leases;
using Kasio.Domain.Repositories;
using Kasio.Domain.Users;
using MediatR;

namespace Kasio.Application.Leases.Queries.GetLeaseById;

public sealed class GetLeaseByIdQueryHandler(
    LeaseAccess leaseAccess,
    ILeaseRepository leaseRepository,
    IRoomRepository roomRepository,
    IPropertyRepository propertyRepository,
    IUserRepository userRepository)
    : IRequestHandler<GetLeaseByIdQuery, ErrorOr<LeaseResponse>>
{
    public async Task<ErrorOr<LeaseResponse>> Handle(
        GetLeaseByIdQuery request, CancellationToken cancellationToken)
    {
        var access = await leaseAccess.LoadAsync(request.ActorUserId, cancellationToken);

        if (access.IsError)
            return access.Errors;

        var actor = access.Value;
        var id = new LeaseId(request.LeaseId);

        var lease = actor.IsRenter
            ? await leaseRepository.GetByIdForRenterAsync(id, actor.Actor.Id, cancellationToken)
            : await leaseRepository.GetByIdForTenantAsync(id, actor.TenantId, cancellationToken);

        if (lease is null)
            return LeaseErrors.NotFound;

        var response = LeaseMapping.ToResponse(lease);

        if (lease.RepresentativeUserId is { } representativeId)
        {
            var representative = await userRepository.GetByIdAsync(
                representativeId, cancellationToken);
            response.RepresentativeFullName = representative?.FullName;
            response.RepresentativeEmail = representative?.Email;
        }

        var room = await roomRepository.GetByIdForTenantAsync(
            lease.RoomId, lease.TenantId, cancellationToken);
        var property = room is null
            ? null
            : await propertyRepository.GetByIdForTenantAsync(
                room.PropertyId, lease.TenantId, cancellationToken);

        response.RoomCode = room?.Code;
        response.PropertyName = property?.Name;

        return response;
    }
}
