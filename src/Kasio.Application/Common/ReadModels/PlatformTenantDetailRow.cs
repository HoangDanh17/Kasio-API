namespace Kasio.Application.Common.ReadModels;

/// <summary>Chi tiết nhà trọ cho Platform Admin, gồm danh sách cơ sở.</summary>
public sealed record PlatformTenantDetailRow(
    Guid TenantId,
    string Name,
    string Status,
    DateTime CreatedAt,
    string? OwnerName,
    string? OwnerEmail,
    IReadOnlyList<PlatformTenantPropertyRow> Properties);
