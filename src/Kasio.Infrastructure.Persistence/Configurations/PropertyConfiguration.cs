using Kasio.Domain.Properties;
using Kasio.Domain.Tenants;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Kasio.Infrastructure.Persistence.Configurations;

public sealed class PropertyConfiguration : IEntityTypeConfiguration<Property>
{
    public void Configure(EntityTypeBuilder<Property> builder)
    {
        builder.ToTable("Properties");

        builder.HasKey(p => p.Id);

        builder.Property(p => p.Id)
            .HasColumnName("PropertyID")
            .HasConversion(id => id.Value, value => new PropertyId(value))
            .ValueGeneratedNever();

        builder.Property(p => p.TenantId)
            .HasColumnName("TenantID")
            .HasConversion(id => id.Value, value => new TenantId(value));

        builder.HasOne<Tenant>()
            .WithMany()
            .HasForeignKey(p => p.TenantId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(p => p.TenantId);

        builder.Property(p => p.Name).IsRequired().HasMaxLength(200);
        builder.Property(p => p.Address).IsRequired().HasMaxLength(500);
        builder.Property(p => p.Province).IsRequired().HasMaxLength(100).HasDefaultValue("");
        builder.Property(p => p.Ward).IsRequired().HasMaxLength(100).HasDefaultValue("");

        var amenities = builder.Property(p => p.Amenities)
            .HasConversion(StringListJson.Converter)
            .HasColumnType("jsonb")
            .HasDefaultValueSql("'[]'::jsonb");

        amenities.Metadata.SetValueComparer(StringListJson.Comparer);

        builder.Property(p => p.Rules).HasMaxLength(2000);
        builder.Property(p => p.Notes).HasMaxLength(2000);

        builder.Property(p => p.Status)
            .HasConversion<string>()
            .HasMaxLength(20)
            .HasDefaultValue(PropertyStatus.Active);

        builder.Property(p => p.ArchivedAt);
        builder.Property(p => p.CreatedAt).IsRequired();
        builder.Property(p => p.UpdatedAt).IsRequired().HasDefaultValueSql("now()");

        builder.HasIndex(p => new { p.TenantId, p.Status });

        builder.Ignore(p => p.DomainEvents);
    }
}
