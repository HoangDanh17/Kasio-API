namespace Kasio.Contracts.Tenant;

public sealed record PlatformTenantDetailResponse(
    Guid Id,
    string Name,
    string Status,
    DateTime CreatedAt,
    string? OwnerName,
    string? OwnerEmail,
    IReadOnlyList<PlatformTenantPropertyResponse> Properties);
