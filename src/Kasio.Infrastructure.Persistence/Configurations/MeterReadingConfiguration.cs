using Kasio.Domain.Leases;
using Kasio.Domain.MeterReadings;
using Kasio.Domain.Rooms;
using Kasio.Domain.Tenants;
using Kasio.Domain.Users;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Kasio.Infrastructure.Persistence.Configurations;

public sealed class MeterReadingConfiguration : IEntityTypeConfiguration<MeterReading>
{
    public void Configure(EntityTypeBuilder<MeterReading> builder)
    {
        builder.ToTable("MeterReadings");
        builder.HasKey(reading => reading.Id);

        ConfigureIdentifiers(builder);
        ConfigureProperties(builder);
        ConfigureIndexes(builder);

        builder.Ignore(reading => reading.ElectricityUsage);
        builder.Ignore(reading => reading.WaterUsage);
        builder.Ignore(reading => reading.DomainEvents);
    }

    private static void ConfigureIdentifiers(EntityTypeBuilder<MeterReading> builder)
    {
        builder.Property(reading => reading.Id)
            .HasColumnName("MeterReadingID")
            .HasConversion(id => id.Value, value => new MeterReadingId(value))
            .ValueGeneratedNever();

        builder.Property(reading => reading.TenantId)
            .HasColumnName("TenantID")
            .HasConversion(id => id.Value, value => new TenantId(value));

        builder.Property(reading => reading.LeaseId)
            .HasColumnName("LeaseID")
            .HasConversion(id => id.Value, value => new LeaseId(value));

        builder.Property(reading => reading.RoomId)
            .HasColumnName("RoomID")
            .HasConversion(id => id.Value, value => new RoomId(value));

        builder.Property(reading => reading.CreatedByUserId)
            .HasColumnName("CreatedByUserID")
            .HasConversion(id => id.Value, value => new UserId(value));

        builder.HasOne<Tenant>().WithMany()
            .HasForeignKey(reading => reading.TenantId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<Lease>().WithMany()
            .HasForeignKey(reading => reading.LeaseId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<Room>().WithMany()
            .HasForeignKey(reading => reading.RoomId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<User>().WithMany()
            .HasForeignKey(reading => reading.CreatedByUserId)
            .OnDelete(DeleteBehavior.Restrict);
    }

    private static void ConfigureProperties(EntityTypeBuilder<MeterReading> builder)
    {
        builder.Property(reading => reading.PeriodYear).IsRequired();
        builder.Property(reading => reading.PeriodMonth).IsRequired();
        builder.Property(reading => reading.ElectricityPreviousReading).HasColumnType("numeric(12,2)");
        builder.Property(reading => reading.ElectricityCurrentReading).HasColumnType("numeric(12,2)");
        builder.Property(reading => reading.WaterPreviousReading).HasColumnType("numeric(12,2)");
        builder.Property(reading => reading.WaterCurrentReading).HasColumnType("numeric(12,2)");
        builder.Property(reading => reading.ElectricityUnitPrice).IsRequired();
        builder.Property(reading => reading.WaterUnitPrice).IsRequired();
        builder.Property(reading => reading.ElectricityPhotoUrl).HasMaxLength(500);
        builder.Property(reading => reading.WaterPhotoUrl).HasMaxLength(500);
        builder.Property(reading => reading.MeterReplaced).IsRequired();
        builder.Property(reading => reading.Note).HasMaxLength(1000);

        builder.Property(reading => reading.Status)
            .HasConversion<string>()
            .HasMaxLength(30)
            .HasDefaultValue(MeterReadingStatus.Draft);

        builder.Property(reading => reading.CreatedAt).IsRequired();
        builder.Property(reading => reading.UpdatedAt).IsRequired().HasDefaultValueSql("now()");
        builder.Property(reading => reading.SubmittedAt);
        builder.Property(reading => reading.ConfirmedAt);
        builder.Property(reading => reading.DisputedAt);
        builder.Property(reading => reading.DisputeReason).HasMaxLength(1000);
        builder.Property(reading => reading.OwnerResponse).HasMaxLength(1000);
        builder.Property(reading => reading.OwnerRespondedAt);
    }

    private static void ConfigureIndexes(EntityTypeBuilder<MeterReading> builder)
    {
        builder.HasIndex(reading => new
        {
            reading.LeaseId,
            reading.PeriodYear,
            reading.PeriodMonth
        }).IsUnique();

        builder.HasIndex(reading => new
        {
            reading.TenantId,
            reading.PeriodYear,
            reading.PeriodMonth
        });
    }
}
