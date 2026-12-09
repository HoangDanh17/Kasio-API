using Kasio.Domain.ConditionReports;
using Kasio.Domain.Users;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Kasio.Infrastructure.Persistence.Configurations;

public sealed class ConditionReportPhotoConfiguration : IEntityTypeConfiguration<ConditionReportPhoto>
{
    public void Configure(EntityTypeBuilder<ConditionReportPhoto> builder)
    {
        builder.ToTable("ConditionReportPhotos");
        builder.HasKey(photo => photo.Id);

        builder.Property(photo => photo.Id)
            .HasColumnName("ConditionReportPhotoID")
            .HasConversion(id => id.Value, value => new ConditionReportPhotoId(value))
            .ValueGeneratedNever();

        builder.Property(photo => photo.Url).IsRequired().HasMaxLength(500);
        builder.Property(photo => photo.UploadedAt).IsRequired();
        builder.Property(photo => photo.UploadedByUserId)
            .HasColumnName("UploadedByUserID")
            .HasConversion(id => id.Value, value => new UserId(value));

        builder.HasOne<User>().WithMany()
            .HasForeignKey(photo => photo.UploadedByUserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex("ConditionReportItemID");
    }
}
