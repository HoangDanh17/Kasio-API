using Kasio.Domain.Common;
using Kasio.Domain.Tenants;
using Kasio.Domain.Users;

namespace Kasio.Domain.Leases;

/// <summary>Audit append-only cho mọi thay đổi Lease.</summary>
public sealed class LeaseRevision : Entity<LeaseRevisionId>
{
    public TenantId TenantId { get; private set; }
    public LeaseId LeaseId { get; private set; }
    public int RevisionNo { get; private set; }
    public string ChangeType { get; private set; } = null!;
    public string? BeforeHash { get; private set; }
    public string AfterHash { get; private set; } = null!;
    public string Snapshot { get; private set; } = null!;
    public UserId ActorUserId { get; private set; }
    public string? Reason { get; private set; }
    public DateTime CreatedAt { get; private set; }

    private LeaseRevision() { }

    private LeaseRevision(
        LeaseRevisionId id,
        TenantId tenantId,
        LeaseId leaseId,
        int revisionNo,
        string changeType,
        string? beforeHash,
        string afterHash,
        string snapshot,
        UserId actorUserId,
        string? reason,
        DateTime createdAt)
    {
        Id = id;
        TenantId = tenantId;
        LeaseId = leaseId;
        RevisionNo = revisionNo;
        ChangeType = changeType;
        BeforeHash = beforeHash;
        AfterHash = afterHash;
        Snapshot = snapshot;
        ActorUserId = actorUserId;
        Reason = reason;
        CreatedAt = createdAt;
    }

    public static LeaseRevision Create(
        TenantId tenantId,
        LeaseId leaseId,
        int revisionNo,
        string changeType,
        string? beforeHash,
        string afterHash,
        string snapshot,
        UserId actorUserId,
        string? reason) =>
        new(
            LeaseRevisionId.New(),
            tenantId,
            leaseId,
            revisionNo,
            changeType,
            beforeHash,
            afterHash,
            snapshot,
            actorUserId,
            string.IsNullOrWhiteSpace(reason) ? null : reason.Trim(),
            DateTime.UtcNow);
}
