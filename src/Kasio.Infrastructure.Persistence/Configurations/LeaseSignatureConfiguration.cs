using Kasio.Domain.Leases;
using Kasio.Domain.Tenants;
using Kasio.Domain.Users;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Kasio.Infrastructure.Persistence.Configurations;

public sealed class LeaseSignatureConfiguration : IEntityTypeConfiguration<LeaseSignature>
{
    public void Configure(EntityTypeBuilder<LeaseSignature> builder)
    {
        builder.ToTable("LeaseSignatures");
        builder.HasKey(signature => signature.Id);

        builder.Property(signature => signature.Id)
            .HasColumnName("LeaseSignatureID")
            .HasConversion(id => id.Value, value => new LeaseSignatureId(value))
            .ValueGeneratedNever();

        builder.Property(signature => signature.TenantId)
            .HasConversion(id => id.Value, value => new TenantId(value));
        builder.Property(signature => signature.LeaseVersionId)
            .HasConversion(id => id.Value, value => new LeaseVersionId(value));
        builder.Property(signature => signature.UserId)
            .HasConversion(id => id.Value, value => new UserId(value));

        builder.Property(signature => signature.Role).IsRequired().HasMaxLength(30);
        builder.Property(signature => signature.SignedAt).IsRequired();
        builder.Property(signature => signature.Ip).HasMaxLength(100);
        builder.Property(signature => signature.Device).HasMaxLength(500);
        builder.Property(signature => signature.Hash).IsRequired().HasMaxLength(128);
        builder.Property(signature => signature.ConsentVersion).IsRequired().HasMaxLength(50);
        builder.Property(signature => signature.CreatedAt).IsRequired();

        builder.HasOne<LeaseVersion>().WithMany()
            .HasForeignKey(signature => signature.LeaseVersionId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(signature => signature.LeaseVersionId);
        builder.HasIndex(signature => new { signature.TenantId, signature.UserId });
    }
}
