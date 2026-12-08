using Kasio.Domain.Common;
using Kasio.Domain.Tenants;
using Kasio.Domain.Users;

namespace Kasio.Domain.Leases;

/// <summary>Xác nhận trên web của Renter; không phải chữ ký số pháp lý.</summary>
public sealed class LeaseSignature : Entity<LeaseSignatureId>
{
    public TenantId TenantId { get; private set; }
    public LeaseVersionId LeaseVersionId { get; private set; }
    public UserId UserId { get; private set; }
    public string Role { get; private set; } = null!;
    public DateTime SignedAt { get; private set; }
    public string? Ip { get; private set; }
    public string? Device { get; private set; }
    public string Hash { get; private set; } = null!;
    public string ConsentVersion { get; private set; } = null!;
    public DateTime CreatedAt { get; private set; }

    private LeaseSignature() { }

    private LeaseSignature(
        LeaseSignatureId id,
        TenantId tenantId,
        LeaseVersionId leaseVersionId,
        UserId userId,
        string role,
        DateTime signedAt,
        string? ip,
        string? device,
        string hash,
        string consentVersion,
        DateTime createdAt)
    {
        Id = id;
        TenantId = tenantId;
        LeaseVersionId = leaseVersionId;
        UserId = userId;
        Role = role;
        SignedAt = signedAt;
        Ip = ip;
        Device = device;
        Hash = hash;
        ConsentVersion = consentVersion;
        CreatedAt = createdAt;
    }

    public static LeaseSignature Create(
        TenantId tenantId,
        LeaseVersionId leaseVersionId,
        UserId userId,
        string role,
        string? ip,
        string? device,
        string hash,
        string consentVersion) =>
        new(
            LeaseSignatureId.New(),
            tenantId,
            leaseVersionId,
            userId,
            role,
            DateTime.UtcNow,
            ip,
            device,
            hash,
            consentVersion,
            DateTime.UtcNow);
}
