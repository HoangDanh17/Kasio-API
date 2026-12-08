using ErrorOr;
using Kasio.Application.Leases;
using Kasio.Contracts.Common;
using Kasio.Contracts.Lease;
using Kasio.Domain.Repositories;
using MediatR;

namespace Kasio.Application.Leases.Queries.GetLeases;

public sealed class GetLeasesQueryHandler(
    LeaseAccess leaseAccess,
    ILeaseRepository leaseRepository,
    IRoomRepository roomRepository,
    IPropertyRepository propertyRepository)
    : IRequestHandler<GetLeasesQuery, ErrorOr<PagedResponse<LeaseResponse>>>
{
    public async Task<ErrorOr<PagedResponse<LeaseResponse>>> Handle(
        GetLeasesQuery request, CancellationToken cancellationToken)
    {
        var access = await leaseAccess.LoadAsync(request.ActorUserId, cancellationToken);

        if (access.IsError)
            return access.Errors;

        var page = Math.Max(1, request.Page);
        var pageSize = Math.Clamp(request.PageSize <= 0 ? 20 : request.PageSize, 1, 100);

        var leases = await leaseRepository.GetPageForTenantAsync(
            access.Value.TenantId, request.Status, request.Search, page, pageSize, cancellationToken);

        var total = await leaseRepository.CountForTenantAsync(
            access.Value.TenantId, request.Status, request.Search, cancellationToken);

        var items = new List<LeaseResponse>(leases.Count);

        foreach (var lease in leases)
        {
            var room = await roomRepository.GetByIdForTenantAsync(
                lease.RoomId, lease.TenantId, cancellationToken);
            var property = room is null
                ? null
                : await propertyRepository.GetByIdForTenantAsync(
                    room.PropertyId, lease.TenantId, cancellationToken);

            var response = LeaseMapping.ToResponse(lease);
            response.RoomCode = room?.Code;
            response.PropertyName = property?.Name;
            items.Add(response);
        }

        return new PagedResponse<LeaseResponse>(page, pageSize, total, items);
    }
}
