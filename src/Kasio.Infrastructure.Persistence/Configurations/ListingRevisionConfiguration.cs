using Kasio.Domain.Listings;
using Kasio.Domain.Users;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Kasio.Infrastructure.Persistence.Configurations;

public sealed class ListingRevisionConfiguration : IEntityTypeConfiguration<ListingRevision>
{
    public void Configure(EntityTypeBuilder<ListingRevision> builder)
    {
        builder.ToTable("ListingRevisions");
        builder.HasKey(revision => revision.Id);

        builder.Property(revision => revision.Id)
            .HasColumnName("ListingRevisionID")
            .HasConversion(id => id.Value, value => new ListingRevisionId(value))
            .ValueGeneratedNever();

        builder.Property(revision => revision.ListingId)
            .HasColumnName("ListingID")
            .HasConversion(id => id.Value, value => new ListingId(value));

        builder.Property(revision => revision.ReviewedByUserId)
            .HasColumnName("ReviewedByUserID")
            .HasConversion(
                id => id == null ? (Guid?)null : id.Value.Value,
                value => value == null ? null : new UserId(value.Value));

        builder.Property(revision => revision.RevisionNo).IsRequired();
        builder.Property(revision => revision.Title).IsRequired().HasMaxLength(200);
        builder.Property(revision => revision.Description).IsRequired().HasMaxLength(4000);
        builder.Property(revision => revision.Rent).IsRequired();
        builder.Property(revision => revision.Deposit).IsRequired();
        builder.Property(revision => revision.Area).HasColumnType("numeric(10,2)");
        builder.Property(revision => revision.AddressHidden).IsRequired();
        builder.Property(revision => revision.Amenities)
            .HasField("_amenities")
            .HasColumnType("text[]")
            .UsePropertyAccessMode(PropertyAccessMode.Field);
        builder.Property(revision => revision.Status)
            .HasConversion<string>()
            .HasMaxLength(30)
            .HasDefaultValue(ListingRevisionStatus.PendingReview);
        builder.Property(revision => revision.RejectReason).HasMaxLength(1000);
        builder.Property(revision => revision.ReviewedAt);
        builder.Property(revision => revision.CreatedAt).IsRequired();

        builder.HasMany(revision => revision.Photos)
            .WithOne()
            .HasForeignKey(photo => photo.RevisionId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Navigation(revision => revision.Photos)
            .HasField("_photos")
            .UsePropertyAccessMode(PropertyAccessMode.Field);

        builder.HasOne<User>().WithMany().HasForeignKey(revision => revision.ReviewedByUserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(revision => new { revision.ListingId, revision.RevisionNo }).IsUnique();
        builder.HasIndex(revision => revision.Status);
    }
}
