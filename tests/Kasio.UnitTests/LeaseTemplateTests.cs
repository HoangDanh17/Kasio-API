using Kasio.Domain.Leases;
using Kasio.Domain.Tenants;
using Kasio.Domain.Users;
using Xunit;

namespace Kasio.UnitTests;

public sealed class LeaseTemplateTests
{
    [Fact]
    public void Create_starts_as_draft_and_validates_scope()
    {
        var template = CreateTemplate();

        Assert.Equal(LeaseTemplateStatus.Draft, template.Status);
        Assert.Equal(1, template.Version);
        Assert.Single(template.DomainEvents);

        Assert.Equal("LeaseTemplate.InvalidScope", LeaseTemplate.Create(
            LeaseTemplateScope.Tenant,
            tenantId: null,
            "code",
            "Mẫu",
            "Nội dung",
            UserId.New(),
            1).FirstError.Code);
    }

    [Fact]
    public void Publish_and_archive_follow_lifecycle()
    {
        var template = CreateTemplate();
        var actor = UserId.New();

        Assert.False(template.Publish(actor).IsError);
        Assert.Equal(LeaseTemplateStatus.Published, template.Status);
        Assert.NotNull(template.PublishedAt);

        Assert.False(template.Publish(actor).IsError);
        Assert.False(template.Archive(actor).IsError);
        Assert.Equal(LeaseTemplateStatus.Archived, template.Status);
        Assert.NotNull(template.ArchivedAt);

        Assert.False(template.Publish(actor).IsError);
        Assert.Equal(LeaseTemplateStatus.Published, template.Status);
    }

    [Fact]
    public void Tenant_template_requires_a_tenant()
    {
        var template = LeaseTemplate.Create(
            LeaseTemplateScope.Tenant,
            TenantId.New(),
            "tenant-standard",
            "Mẫu tenant",
            "Nội dung",
            UserId.New(),
            1);

        Assert.False(template.IsError);
        Assert.Equal(LeaseTemplateScope.Tenant, template.Value.Scope);
    }

    private static LeaseTemplate CreateTemplate() =>
        LeaseTemplate.Create(
            LeaseTemplateScope.System,
            tenantId: null,
            "system-standard",
            "Mẫu hợp đồng",
            "Điều 1. Nội dung mẫu.",
            UserId.New(),
            1).Value;
}
