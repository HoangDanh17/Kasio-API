using Kasio.Application.Common.ReadModels;
using Kasio.Contracts.Tenant;
using Kasio.Domain.Tenants;
using Kasio.Domain.Users;
using Riok.Mapperly.Abstractions;

namespace Kasio.Application.Tenants;

[Mapper(RequiredMappingStrategy = RequiredMappingStrategy.Target)]
internal static partial class TenantMapping
{
    public static partial TenantResponse ToResponse(Tenant tenant);

    [MapProperty(nameof(PlatformTenantRow.TenantId), nameof(PlatformTenantResponse.Id))]
    public static partial PlatformTenantResponse ToResponse(PlatformTenantRow row);

    public static PlatformTenantDetailResponse ToDetailResponse(PlatformTenantDetailRow row) =>
        new(
            row.TenantId,
            row.Name,
            row.Status,
            row.CreatedAt,
            row.OwnerName,
            row.OwnerEmail,
            row.Properties
                .Select(property => new PlatformTenantPropertyResponse(
                    property.Id,
                    property.Name,
                    property.Address,
                    property.Province,
                    property.Ward,
                    property.Status,
                    property.Amenities,
                    property.Rules,
                    property.Notes,
                    property.RoomCount,
                    property.OccupiedRoomCount))
                .ToList());

    private static Guid MapTenantId(TenantId id) => id.Value;

    private static Guid? MapOwnerUserId(UserId? ownerUserId) => ownerUserId?.Value;

    private static string MapStatus(TenantStatus status) => status.ToString();
}
