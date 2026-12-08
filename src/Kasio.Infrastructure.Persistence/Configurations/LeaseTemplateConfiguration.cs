using Kasio.Domain.Leases;
using Kasio.Domain.Tenants;
using Kasio.Domain.Users;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Kasio.Infrastructure.Persistence.Configurations;

public sealed class LeaseTemplateConfiguration : IEntityTypeConfiguration<LeaseTemplate>
{
    public void Configure(EntityTypeBuilder<LeaseTemplate> builder)
    {
        builder.ToTable("LeaseTemplates");

        builder.HasKey(template => template.Id);

        builder.Property(template => template.Id)
            .HasColumnName("TemplateID")
            .HasConversion(id => id.Value, value => new LeaseTemplateId(value))
            .ValueGeneratedNever();

        builder.Property(template => template.Scope).HasConversion<string>().HasMaxLength(20);
        builder.Property(template => template.TenantId)
            .HasColumnName("TenantID")
            .HasConversion(
                id => id.HasValue ? id.Value.Value : (Guid?)null,
                value => value.HasValue ? new TenantId(value.Value) : (TenantId?)null);

        builder.Property(template => template.Code).IsRequired().HasMaxLength(50);
        builder.Property(template => template.Name).IsRequired().HasMaxLength(200);
        builder.Property(template => template.Version).IsRequired();
        builder.Property(template => template.Body).IsRequired().HasColumnType("text");
        builder.Property(template => template.Status).HasConversion<string>().HasMaxLength(20);
        builder.Property(template => template.CreatedBy)
            .HasConversion(id => id.Value, value => new UserId(value));
        builder.Property(template => template.CreatedAt).IsRequired();
        builder.Property(template => template.PublishedAt);
        builder.Property(template => template.ArchivedAt);

        builder.HasOne<Tenant>()
            .WithMany()
            .HasForeignKey(template => template.TenantId)
            .OnDelete(DeleteBehavior.Restrict);

        // Version unique theo scope. Postgres coi NULL là khác nhau nên tách index system/tenant.
        builder.HasIndex(template => new { template.Code, template.Version })
            .HasDatabaseName("IX_LeaseTemplates_System_Code_Version")
            .IsUnique()
            .HasFilter("\"Scope\" = 'System'");

        builder.HasIndex(template => new { template.TenantId, template.Code, template.Version })
            .HasDatabaseName("IX_LeaseTemplates_Tenant_Code_Version")
            .IsUnique()
            .HasFilter("\"Scope\" = 'Tenant'");

        // Chỉ một version Published cho mỗi code/scope/tenant.
        builder.HasIndex(template => template.Code)
            .HasDatabaseName("IX_LeaseTemplates_System_Code_Published")
            .IsUnique()
            .HasFilter("\"Scope\" = 'System' AND \"Status\" = 'Published'");

        builder.HasIndex(template => new { template.TenantId, template.Code })
            .HasDatabaseName("IX_LeaseTemplates_Tenant_Code_Published")
            .IsUnique()
            .HasFilter("\"Scope\" = 'Tenant' AND \"Status\" = 'Published'");

        builder.Ignore(template => template.DomainEvents);
    }
}
