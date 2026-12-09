using Kasio.Domain.ConditionReports;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Kasio.Infrastructure.Persistence.Configurations;

public sealed class ConditionReportItemConfiguration : IEntityTypeConfiguration<ConditionReportItem>
{
    public void Configure(EntityTypeBuilder<ConditionReportItem> builder)
    {
        builder.ToTable("ConditionReportItems");
        builder.HasKey(item => item.Id);

        builder.Property(item => item.Id)
            .HasColumnName("ConditionReportItemID")
            .HasConversion(id => id.Value, value => new ConditionReportItemId(value))
            .ValueGeneratedNever();

        builder.Property(item => item.Area).IsRequired().HasMaxLength(100);
        builder.Property(item => item.Condition)
            .HasConversion<string>()
            .HasMaxLength(20)
            .IsRequired();
        builder.Property(item => item.Note).HasMaxLength(1000);
        builder.Property(item => item.SortOrder).IsRequired();

        builder.HasMany(item => item.Photos)
            .WithOne()
            .HasForeignKey("ConditionReportItemID")
            .OnDelete(DeleteBehavior.Cascade);

        builder.Navigation(item => item.Photos)
            .UsePropertyAccessMode(PropertyAccessMode.Field);

        builder.HasIndex("ConditionReportID");
    }
}
