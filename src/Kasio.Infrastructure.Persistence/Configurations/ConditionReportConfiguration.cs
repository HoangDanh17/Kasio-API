#pragma warning disable MA0051
using Kasio.Domain.ConditionReports;
using Kasio.Domain.Leases;
using Kasio.Domain.Rooms;
using Kasio.Domain.Tenants;
using Kasio.Domain.Users;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Kasio.Infrastructure.Persistence.Configurations;

public sealed class ConditionReportConfiguration : IEntityTypeConfiguration<ConditionReport>
{
    public void Configure(EntityTypeBuilder<ConditionReport> builder)
    {
        builder.ToTable("ConditionReports");
        builder.HasKey(report => report.Id);

        builder.Property(report => report.Id)
            .HasColumnName("ConditionReportID")
            .HasConversion(id => id.Value, value => new ConditionReportId(value))
            .ValueGeneratedNever();

        builder.Property(report => report.TenantId)
            .HasColumnName("TenantID")
            .HasConversion(id => id.Value, value => new TenantId(value));

        builder.Property(report => report.LeaseId)
            .HasColumnName("LeaseID")
            .HasConversion(id => id.Value, value => new LeaseId(value));

        builder.Property(report => report.RoomId)
            .HasColumnName("RoomID")
            .HasConversion(id => id.Value, value => new RoomId(value));

        builder.Property(report => report.CreatedByUserId)
            .HasColumnName("CreatedByUserID")
            .HasConversion(id => id.Value, value => new UserId(value));

        builder.HasOne<Tenant>().WithMany()
            .HasForeignKey(report => report.TenantId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<Lease>().WithMany()
            .HasForeignKey(report => report.LeaseId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<Room>().WithMany()
            .HasForeignKey(report => report.RoomId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<User>().WithMany()
            .HasForeignKey(report => report.CreatedByUserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(report => report.Type)
            .HasConversion<string>()
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(report => report.Status)
            .HasConversion<string>()
            .HasMaxLength(30)
            .IsRequired();

        builder.Property(report => report.Note).HasMaxLength(2000);
        builder.Property(report => report.CreatedAt).IsRequired();
        builder.Property(report => report.UpdatedAt).IsRequired().HasDefaultValueSql("now()");
        builder.Property(report => report.SubmittedAt);
        builder.Property(report => report.DisputedAt);
        builder.Property(report => report.LockedAt);
        builder.Property(report => report.RenterDisputeReason).HasMaxLength(1000);
        builder.Property(report => report.UnconfirmedCheckout).IsRequired().HasDefaultValue(false);

        builder.HasMany(report => report.Items)
            .WithOne()
            .HasForeignKey("ConditionReportID")
            .OnDelete(DeleteBehavior.Cascade);

        builder.Navigation(report => report.Items)
            .UsePropertyAccessMode(PropertyAccessMode.Field);

        builder.HasIndex(report => new { report.TenantId, report.LeaseId });
        builder.HasIndex(report => new { report.LeaseId, report.Type }).IsUnique();
        builder.Ignore(report => report.DomainEvents);
    }
}
