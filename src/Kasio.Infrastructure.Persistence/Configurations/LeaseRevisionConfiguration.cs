using Kasio.Domain.Leases;
using Kasio.Domain.Tenants;
using Kasio.Domain.Users;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Kasio.Infrastructure.Persistence.Configurations;

public sealed class LeaseRevisionConfiguration : IEntityTypeConfiguration<LeaseRevision>
{
    public void Configure(EntityTypeBuilder<LeaseRevision> builder)
    {
        builder.ToTable("LeaseRevisions");
        builder.HasKey(revision => revision.Id);

        builder.Property(revision => revision.Id)
            .HasColumnName("LeaseRevisionID")
            .HasConversion(id => id.Value, value => new LeaseRevisionId(value))
            .ValueGeneratedNever();

        builder.Property(revision => revision.TenantId)
            .HasConversion(id => id.Value, value => new TenantId(value));
        builder.Property(revision => revision.LeaseId)
            .HasConversion(id => id.Value, value => new LeaseId(value));
        builder.Property(revision => revision.ActorUserId)
            .HasConversion(id => id.Value, value => new UserId(value));

        builder.Property(revision => revision.ChangeType).IsRequired().HasMaxLength(50);
        builder.Property(revision => revision.BeforeHash).HasMaxLength(128);
        builder.Property(revision => revision.AfterHash).IsRequired().HasMaxLength(128);
        builder.Property(revision => revision.Snapshot).IsRequired().HasColumnType("jsonb");
        builder.Property(revision => revision.Reason).HasMaxLength(1000);
        builder.Property(revision => revision.CreatedAt).IsRequired();

        builder.HasOne<Lease>().WithMany()
            .HasForeignKey(revision => revision.LeaseId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(revision => new { revision.LeaseId, revision.RevisionNo }).IsUnique();
        builder.HasIndex(revision => new { revision.TenantId, revision.LeaseId });
    }
}
