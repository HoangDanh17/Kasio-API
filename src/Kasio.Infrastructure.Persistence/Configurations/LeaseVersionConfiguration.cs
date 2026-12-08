using Kasio.Domain.Leases;
using Kasio.Domain.Tenants;
using Kasio.Domain.Users;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Kasio.Infrastructure.Persistence.Configurations;

public sealed class LeaseVersionConfiguration : IEntityTypeConfiguration<LeaseVersion>
{
    public void Configure(EntityTypeBuilder<LeaseVersion> builder)
    {
        builder.ToTable("LeaseVersions");
        builder.HasKey(version => version.Id);

        builder.Property(version => version.Id)
            .HasColumnName("LeaseVersionID")
            .HasConversion(id => id.Value, value => new LeaseVersionId(value))
            .ValueGeneratedNever();

        builder.Property(version => version.TenantId)
            .HasConversion(id => id.Value, value => new TenantId(value));
        builder.Property(version => version.LeaseId)
            .HasConversion(id => id.Value, value => new LeaseId(value));
        builder.Property(version => version.TemplateId)
            .HasConversion(id => id.Value, value => new LeaseTemplateId(value));
        builder.Property(version => version.CreatedBy)
            .HasConversion(id => id.Value, value => new UserId(value));

        builder.Property(version => version.ChangeType).IsRequired().HasMaxLength(50);
        builder.Property(version => version.ChangeReason).HasMaxLength(1000);
        builder.Property(version => version.ContentHash).IsRequired().HasMaxLength(128);
        builder.Property(version => version.Snapshot).IsRequired().HasColumnType("jsonb");
        builder.Property(version => version.PdfObjectKey).HasMaxLength(500);
        builder.Property(version => version.PdfHash).HasMaxLength(128);
        builder.Property(version => version.CreatedAt).IsRequired();

        builder.HasOne<Lease>().WithMany()
            .HasForeignKey(version => version.LeaseId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(version => new { version.LeaseId, version.VersionNo }).IsUnique();
        builder.HasIndex(version => new { version.TenantId, version.LeaseId });
    }
}
