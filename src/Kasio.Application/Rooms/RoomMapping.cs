using Kasio.Contracts.Room;
using Kasio.Domain.Properties;
using Kasio.Domain.Rooms;
using Kasio.Domain.Tenants;
using Riok.Mapperly.Abstractions;

namespace Kasio.Application.Rooms;

[Mapper(RequiredMappingStrategy = RequiredMappingStrategy.Target)]
internal static partial class RoomMapping
{
    public static partial RoomResponse ToResponse(Room room);

    private static Guid MapRoomId(RoomId id) => id.Value;

    private static Guid MapTenantId(TenantId id) => id.Value;

    private static Guid MapPropertyId(PropertyId id) => id.Value;

    private static string MapStatus(RoomStatus status) => status.ToString();

    private static RoomAmenityResponse MapAmenity(RoomAmenity amenity) =>
        new(amenity.Name, amenity.Quantity);
}
