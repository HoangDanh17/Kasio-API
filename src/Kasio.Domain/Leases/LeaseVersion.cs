using Kasio.Domain.Common;
using Kasio.Domain.Tenants;
using Kasio.Domain.Users;

namespace Kasio.Domain.Leases;

/// <summary>Snapshot bất biến của nội dung hợp đồng tại một version.</summary>
public sealed class LeaseVersion : Entity<LeaseVersionId>
{
    public TenantId TenantId { get; private set; }
    public LeaseId LeaseId { get; private set; }
    public LeaseTemplateId TemplateId { get; private set; }
    public int TemplateVersion { get; private set; }
    public int VersionNo { get; private set; }
    public string ChangeType { get; private set; } = null!;
    public string? ChangeReason { get; private set; }
    public string ContentHash { get; private set; } = null!;
    public string Snapshot { get; private set; } = null!;
    public string? PdfObjectKey { get; private set; }
    public string? PdfHash { get; private set; }
    public UserId CreatedBy { get; private set; }
    public DateTime CreatedAt { get; private set; }

    private LeaseVersion() { }

    private LeaseVersion(
        LeaseVersionId id,
        TenantId tenantId,
        LeaseId leaseId,
        LeaseTemplateId templateId,
        int templateVersion,
        int versionNo,
        string changeType,
        string? changeReason,
        string contentHash,
        string snapshot,
        string pdfObjectKey,
        string pdfHash,
        UserId createdBy,
        DateTime createdAt)
    {
        Id = id;
        TenantId = tenantId;
        LeaseId = leaseId;
        TemplateId = templateId;
        TemplateVersion = templateVersion;
        VersionNo = versionNo;
        ChangeType = changeType;
        ChangeReason = changeReason;
        ContentHash = contentHash;
        Snapshot = snapshot;
        PdfObjectKey = pdfObjectKey;
        PdfHash = pdfHash;
        CreatedBy = createdBy;
        CreatedAt = createdAt;
    }

    public static LeaseVersion Create(
        TenantId tenantId,
        LeaseId leaseId,
        LeaseTemplateId templateId,
        int templateVersion,
        int versionNo,
        string changeType,
        string? changeReason,
        string contentHash,
        string snapshot,
        string pdfObjectKey,
        string pdfHash,
        UserId createdBy) =>
        new(
            LeaseVersionId.New(),
            tenantId,
            leaseId,
            templateId,
            templateVersion,
            versionNo,
            changeType,
            string.IsNullOrWhiteSpace(changeReason) ? null : changeReason.Trim(),
            contentHash,
            snapshot,
            pdfObjectKey,
            pdfHash,
            createdBy,
            DateTime.UtcNow);
}
