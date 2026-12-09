using Kasio.Domain.Listings;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Kasio.Infrastructure.Persistence.Configurations;

public sealed class ListingPhotoConfiguration : IEntityTypeConfiguration<ListingPhoto>
{
    public void Configure(EntityTypeBuilder<ListingPhoto> builder)
    {
        builder.ToTable("ListingPhotos");
        builder.HasKey(photo => photo.Id);

        builder.Property(photo => photo.Id)
            .HasColumnName("ListingPhotoID")
            .HasConversion(id => id.Value, value => new ListingPhotoId(value))
            .ValueGeneratedNever();

        builder.Property(photo => photo.RevisionId)
            .HasColumnName("ListingRevisionID")
            .HasConversion(id => id.Value, value => new ListingRevisionId(value));

        builder.Property(photo => photo.Url).IsRequired().HasMaxLength(500);
        builder.Property(photo => photo.IsCover).IsRequired();
        builder.Property(photo => photo.SortOrder).IsRequired();

        builder.HasIndex(photo => new { photo.RevisionId, photo.SortOrder });
    }
}
