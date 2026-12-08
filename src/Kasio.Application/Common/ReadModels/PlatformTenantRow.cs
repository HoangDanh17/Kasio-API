namespace Kasio.Application.Common.ReadModels;

/// <summary>Dòng danh sách nhà trọ cho Platform Admin: tenant + chủ sở hữu + số cơ sở.</summary>
public sealed record PlatformTenantRow(
    Guid TenantId,
    string Name,
    string Status,
    DateTime CreatedAt,
    string? OwnerName,
    string? OwnerEmail,
    int PropertyCount);
