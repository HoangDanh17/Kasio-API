using ErrorOr;
using Kasio.Domain.Common;
using Kasio.Domain.Leases.Events;
using Kasio.Domain.Tenants;
using Kasio.Domain.Users;

namespace Kasio.Domain.Leases;

/// <summary>Mẫu hợp đồng bất biến theo version; system do Admin quản lý, tenant do Owner quản lý.</summary>
public sealed class LeaseTemplate : AggregateRoot<LeaseTemplateId>
{
    public LeaseTemplateScope Scope { get; private set; }
    public TenantId? TenantId { get; private set; }
    public string Code { get; private set; } = null!;
    public string Name { get; private set; } = null!;
    public int Version { get; private set; }
    public string Body { get; private set; } = null!;
    public LeaseTemplateStatus Status { get; private set; } = LeaseTemplateStatus.Draft;
    public UserId CreatedBy { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? PublishedAt { get; private set; }
    public DateTime? ArchivedAt { get; private set; }

    private LeaseTemplate() { }

    private LeaseTemplate(
        LeaseTemplateId id,
        LeaseTemplateScope scope,
        TenantId? tenantId,
        string code,
        string name,
        int version,
        string body,
        UserId createdBy,
        DateTime createdAt)
    {
        Id = id;
        Scope = scope;
        TenantId = tenantId;
        Code = code;
        Name = name;
        Version = version;
        Body = body;
        Status = LeaseTemplateStatus.Draft;
        CreatedBy = createdBy;
        CreatedAt = createdAt;
    }

    public static ErrorOr<LeaseTemplate> Create(
        LeaseTemplateScope scope,
        TenantId? tenantId,
        string code,
        string name,
        string body,
        UserId createdBy,
        int version)
    {
        if ((scope == LeaseTemplateScope.System && tenantId is not null)
            || (scope == LeaseTemplateScope.Tenant && tenantId is null))
            return LeaseTemplateErrors.InvalidScope;

        if (string.IsNullOrWhiteSpace(code))
            return LeaseTemplateErrors.InvalidCode;

        if (string.IsNullOrWhiteSpace(name))
            return LeaseTemplateErrors.InvalidName;

        if (string.IsNullOrWhiteSpace(body))
            return LeaseTemplateErrors.InvalidBody;

        if (version <= 0)
            return LeaseTemplateErrors.InvalidVersion;

        var template = new LeaseTemplate(
            LeaseTemplateId.New(),
            scope,
            tenantId,
            code.Trim(),
            name.Trim(),
            version,
            body.Trim(),
            createdBy,
            DateTime.UtcNow);

        template.RaiseDomainEvent(new LeaseTemplateCreatedDomainEvent(
            template.Id, scope, tenantId, template.Code, version, createdBy, DateTime.UtcNow));

        return template;
    }

    public ErrorOr<Success> Publish(UserId publishedBy)
    {
        if (Status == LeaseTemplateStatus.Published)
            return Result.Success;

        Status = LeaseTemplateStatus.Published;
        PublishedAt = DateTime.UtcNow;

        RaiseDomainEvent(new LeaseTemplatePublishedDomainEvent(
            Id, Scope, TenantId, Code, Version, publishedBy, DateTime.UtcNow));

        return Result.Success;
    }

    public ErrorOr<Success> Archive(UserId archivedBy)
    {
        if (Status == LeaseTemplateStatus.Archived)
            return Result.Success;

        Status = LeaseTemplateStatus.Archived;
        ArchivedAt = DateTime.UtcNow;

        RaiseDomainEvent(new LeaseTemplateArchivedDomainEvent(
            Id, Scope, TenantId, Code, Version, archivedBy, DateTime.UtcNow));

        return Result.Success;
    }
}
