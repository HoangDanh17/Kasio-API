using Kasio.Domain.Listings;
using Kasio.Domain.Properties;
using Kasio.Domain.Rooms;
using Kasio.Domain.Tenants;
using Kasio.Domain.Users;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Kasio.Infrastructure.Persistence.Configurations;

public sealed class ListingConfiguration : IEntityTypeConfiguration<Listing>
{
    public void Configure(EntityTypeBuilder<Listing> builder)
    {
        builder.ToTable("Listings");
        builder.HasKey(listing => listing.Id);

        ConfigureIdentifiers(builder);
        ConfigureProperties(builder);

        builder.HasMany(listing => listing.Revisions)
            .WithOne()
            .HasForeignKey(revision => revision.ListingId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Navigation(listing => listing.Revisions)
            .HasField("_revisions")
            .UsePropertyAccessMode(PropertyAccessMode.Field);

        builder.HasIndex(listing => listing.RoomId)
            .IsUnique()
            .HasFilter("\"Status\" <> 'Closed'");

        builder.HasIndex(listing => new { listing.TenantId, listing.Status });

        builder.Ignore(listing => listing.CurrentRevision);
        builder.Ignore(listing => listing.PendingRevision);
        builder.Ignore(listing => listing.DomainEvents);
    }

    private static void ConfigureIdentifiers(EntityTypeBuilder<Listing> builder)
    {
        builder.Property(listing => listing.Id)
            .HasColumnName("ListingID")
            .HasConversion(id => id.Value, value => new ListingId(value))
            .ValueGeneratedNever();

        builder.Property(listing => listing.TenantId)
            .HasColumnName("TenantID")
            .HasConversion(id => id.Value, value => new TenantId(value));

        builder.Property(listing => listing.RoomId)
            .HasColumnName("RoomID")
            .HasConversion(id => id.Value, value => new RoomId(value));

        builder.Property(listing => listing.PropertyId)
            .HasColumnName("PropertyID")
            .HasConversion(id => id.Value, value => new PropertyId(value));

        builder.Property(listing => listing.CreatedByUserId)
            .HasColumnName("CreatedByUserID")
            .HasConversion(id => id.Value, value => new UserId(value));

        builder.Property(listing => listing.CurrentRevisionId)
            .HasColumnName("CurrentRevisionID")
            .HasConversion(
                id => id == null ? (Guid?)null : id.Value.Value,
                value => value == null ? null : new ListingRevisionId(value.Value));

        builder.Property(listing => listing.PendingRevisionId)
            .HasColumnName("PendingRevisionID")
            .HasConversion(
                id => id == null ? (Guid?)null : id.Value.Value,
                value => value == null ? null : new ListingRevisionId(value.Value));

        builder.HasOne<Tenant>().WithMany().HasForeignKey(listing => listing.TenantId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Room>().WithMany().HasForeignKey(listing => listing.RoomId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Property>().WithMany().HasForeignKey(listing => listing.PropertyId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<User>().WithMany().HasForeignKey(listing => listing.CreatedByUserId)
            .OnDelete(DeleteBehavior.Restrict);
    }

    private static void ConfigureProperties(EntityTypeBuilder<Listing> builder)
    {
        builder.Property(listing => listing.Status)
            .HasConversion<string>()
            .HasMaxLength(30)
            .HasDefaultValue(ListingStatus.PendingReview);

        builder.Property(listing => listing.CreatedAt).IsRequired();
        builder.Property(listing => listing.UpdatedAt).IsRequired().HasDefaultValueSql("now()");
        builder.Property(listing => listing.ClosedAt);
        builder.Property(listing => listing.Version).IsRequired();
    }
}
