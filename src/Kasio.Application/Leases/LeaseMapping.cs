using Kasio.Contracts.Lease;
using Kasio.Domain.Leases;
using Kasio.Domain.Rooms;
using Kasio.Domain.Tenants;
using Kasio.Domain.Users;
using Riok.Mapperly.Abstractions;

namespace Kasio.Application.Leases;

[Mapper(RequiredMappingStrategy = RequiredMappingStrategy.Target)]
internal static partial class LeaseMapping
{
    [MapperIgnoreTarget(nameof(LeaseResponse.RoomCode))]
    [MapperIgnoreTarget(nameof(LeaseResponse.PropertyName))]
    [MapperIgnoreTarget(nameof(LeaseResponse.RepresentativeFullName))]
    [MapperIgnoreTarget(nameof(LeaseResponse.RepresentativeEmail))]
    public static partial LeaseResponse ToResponse(Lease lease);

    public static partial LeaseTemplateResponse ToResponse(LeaseTemplate template);

    private static Guid MapLeaseId(LeaseId id) => id.Value;
    private static Guid MapTenantId(TenantId id) => id.Value;
    private static Guid MapRoomId(RoomId id) => id.Value;
    private static Guid? MapUserId(UserId? id) => id?.Value;
    private static Guid MapTemplateId(LeaseTemplateId id) => id.Value;
    private static string MapStatus(LeaseStatus status) => status.ToString();
    private static string MapTemplateStatus(LeaseTemplateStatus status) => status.ToString();
    private static string MapScope(LeaseTemplateScope scope) => scope.ToString();
    private static Guid? MapTenantIdNullable(TenantId? id) => id?.Value;
}
