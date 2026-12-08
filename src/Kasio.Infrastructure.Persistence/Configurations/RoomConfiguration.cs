#pragma warning disable MA0051
using Kasio.Domain.Properties;
using Kasio.Domain.Rooms;
using Kasio.Domain.Tenants;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Kasio.Infrastructure.Persistence.Configurations;

public sealed class RoomConfiguration : IEntityTypeConfiguration<Room>
{
    public void Configure(EntityTypeBuilder<Room> builder)
    {
        builder.ToTable("Rooms");

        builder.HasKey(room => room.Id);

        builder.Property(room => room.Id)
            .HasColumnName("RoomID")
            .HasConversion(id => id.Value, value => new RoomId(value))
            .ValueGeneratedNever();

        builder.Property(room => room.TenantId)
            .HasColumnName("TenantID")
            .HasConversion(id => id.Value, value => new TenantId(value));

        builder.Property(room => room.PropertyId)
            .HasColumnName("PropertyID")
            .HasConversion(id => id.Value, value => new PropertyId(value));

        builder.HasOne<Tenant>()
            .WithMany()
            .HasForeignKey(room => room.TenantId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<Property>()
            .WithMany()
            .HasForeignKey(room => room.PropertyId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(room => room.Code).IsRequired().HasMaxLength(50);
        builder.Property(room => room.Area).HasColumnType("numeric(8,2)");
        builder.Property(room => room.Rent);
        builder.Property(room => room.Deposit);

        var amenities = builder.Property(room => room.Amenities)
            .HasConversion(RoomAmenityListJson.Converter)
            .HasColumnType("jsonb")
            .HasDefaultValueSql("'[]'::jsonb");

        amenities.Metadata.SetValueComparer(RoomAmenityListJson.Comparer);

        var images = builder.Property(room => room.Images)
            .HasConversion(StringListJson.Converter)
            .HasColumnType("jsonb")
            .HasDefaultValueSql("'[]'::jsonb");

        images.Metadata.SetValueComparer(StringListJson.Comparer);

        builder.Property(room => room.Status)
            .HasConversion<string>()
            .HasMaxLength(20)
            .HasDefaultValue(RoomStatus.Vacant);

        builder.Property(room => room.Version)
            .IsConcurrencyToken()
            .HasDefaultValue(1);

        builder.Property(room => room.CreatedAt).IsRequired();
        builder.Property(room => room.UpdatedAt).IsRequired().HasDefaultValueSql("now()");

        builder.HasIndex(room => new { room.TenantId, room.PropertyId, room.Code }).IsUnique();
        builder.HasIndex(room => new { room.TenantId, room.PropertyId });

        builder.Ignore(room => room.DomainEvents);
    }
}
