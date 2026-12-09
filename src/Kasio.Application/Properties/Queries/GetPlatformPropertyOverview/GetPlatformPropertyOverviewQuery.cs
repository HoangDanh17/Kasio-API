#pragma warning disable MA0048
using ErrorOr;
using Kasio.Application.Common.Interfaces;
using Kasio.Application.Common.Messaging;
using Kasio.Contracts.Tenant;
using Kasio.Domain.Properties;
using MediatR;

namespace Kasio.Application.Properties.Queries.GetPlatformPropertyOverview;

public sealed record GetPlatformPropertyOverviewQuery(Guid PropertyId)
    : IQuery<PlatformPropertyOverviewResponse>;

public sealed class GetPlatformPropertyOverviewQueryHandler(IPropertyOverviewReadModel readModel)
    : IRequestHandler<GetPlatformPropertyOverviewQuery, ErrorOr<PlatformPropertyOverviewResponse>>
{
    public async Task<ErrorOr<PlatformPropertyOverviewResponse>> Handle(
        GetPlatformPropertyOverviewQuery request, CancellationToken cancellationToken)
    {
        var document = await readModel.GetAsync(request.PropertyId, cancellationToken);

        if (document is null)
            return PropertyErrors.NotFound;

        return new PlatformPropertyOverviewResponse(
            document.PropertyId,
            document.TenantId,
            document.TenantName,
            document.TenantStatus,
            MapPerson(document.Owner),
            document.Representatives.Select(person => MapPerson(person)!).ToList(),
            document.Name,
            document.Address,
            document.Province,
            document.Ward,
            document.Status,
            document.Amenities,
            document.Rules,
            document.Notes,
            document.Rooms.Select(room => new PlatformPropertyRoomResponse(
                room.RoomId, room.Code, room.Status, room.Rent, room.Deposit, room.Area)).ToList(),
            document.RoomCount,
            document.OccupiedRoomCount,
            document.UpdatedAt);
    }

    private static PlatformPropertyPersonResponse? MapPerson(
        Common.ReadModels.PropertyPersonRead? person) =>
        person is null
            ? null
            : new PlatformPropertyPersonResponse(
                person.UserId, person.FullName, person.Email, person.PhoneNumber);
}
