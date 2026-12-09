#pragma warning disable MA0051
using Kasio.Domain.Invoices;
using Kasio.Domain.Leases;
using Kasio.Domain.MeterReadings;
using Kasio.Domain.Rooms;
using Kasio.Domain.Tenants;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Kasio.Infrastructure.Persistence.Configurations;

public sealed class InvoiceConfiguration : IEntityTypeConfiguration<Invoice>
{
    public void Configure(EntityTypeBuilder<Invoice> builder)
    {
        builder.ToTable("Invoices");
        builder.HasKey(invoice => invoice.Id);

        builder.Property(invoice => invoice.Id)
            .HasColumnName("InvoiceID")
            .HasConversion(id => id.Value, value => new InvoiceId(value))
            .ValueGeneratedNever();

        builder.Property(invoice => invoice.TenantId)
            .HasColumnName("TenantID")
            .HasConversion(id => id.Value, value => new TenantId(value));

        builder.Property(invoice => invoice.LeaseId)
            .HasColumnName("LeaseID")
            .HasConversion(id => id.Value, value => new LeaseId(value));

        builder.Property(invoice => invoice.MeterReadingId)
            .HasColumnName("MeterReadingID")
            .HasConversion(
                id => id == null ? (Guid?)null : id.Value.Value,
                value => value == null ? null : new MeterReadingId(value.Value));

        builder.Property(invoice => invoice.RoomId)
            .HasColumnName("RoomID")
            .HasConversion(id => id.Value, value => new RoomId(value));

        builder.HasOne<Tenant>().WithMany()
            .HasForeignKey(invoice => invoice.TenantId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<Lease>().WithMany()
            .HasForeignKey(invoice => invoice.LeaseId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<MeterReading>().WithMany()
            .HasForeignKey(invoice => invoice.MeterReadingId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<Room>().WithMany()
            .HasForeignKey(invoice => invoice.RoomId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(invoice => invoice.RoomCode).IsRequired().HasMaxLength(50);
        builder.Property(invoice => invoice.RenterFullName).IsRequired().HasMaxLength(200);
        builder.Property(invoice => invoice.PeriodYear).IsRequired();
        builder.Property(invoice => invoice.PeriodMonth).IsRequired();
        builder.Property(invoice => invoice.RoomRent).IsRequired();
        builder.Property(invoice => invoice.Electricity).IsRequired();
        builder.Property(invoice => invoice.Water).IsRequired();
        builder.Property(invoice => invoice.ServiceFee).IsRequired();
        builder.Property(invoice => invoice.OtherFee).IsRequired();
        builder.Property(invoice => invoice.ElectricityUsage).HasColumnType("numeric(12,2)");
        builder.Property(invoice => invoice.WaterUsage).HasColumnType("numeric(12,2)");
        builder.Property(invoice => invoice.ElectricityPreviousReading).HasColumnType("numeric(12,2)");
        builder.Property(invoice => invoice.ElectricityCurrentReading).HasColumnType("numeric(12,2)");
        builder.Property(invoice => invoice.WaterPreviousReading).HasColumnType("numeric(12,2)");
        builder.Property(invoice => invoice.WaterCurrentReading).HasColumnType("numeric(12,2)");
        builder.Property(invoice => invoice.ElectricityUnitPrice);
        builder.Property(invoice => invoice.WaterUnitPrice);
        builder.Ignore(invoice => invoice.Total);
        builder.Ignore(invoice => invoice.IsOutstanding);

        builder.Property(invoice => invoice.Status)
            .HasConversion<string>()
            .HasMaxLength(40)
            .HasDefaultValue(InvoiceStatus.PendingRenterConfirmation);

        builder.Property(invoice => invoice.UnconfirmedReading).IsRequired().HasDefaultValue(false);
        builder.Property(invoice => invoice.UnconfirmedInvoice).IsRequired().HasDefaultValue(false);
        builder.Property(invoice => invoice.IssuedReminderSentAt);
        builder.Property(invoice => invoice.DueReminderSentAt);
        builder.Property(invoice => invoice.OverdueReminderSentAt);

        builder.Property(invoice => invoice.DueDate).IsRequired();
        builder.Property(invoice => invoice.Note).HasMaxLength(1000);
        builder.Property(invoice => invoice.PaymentProofUrl).HasMaxLength(500);
        builder.Property(invoice => invoice.DisputeReason).HasMaxLength(1000);
        builder.Property(invoice => invoice.OwnerDisputeResponse).HasMaxLength(1000);
        builder.Property(invoice => invoice.DisputeRespondedAt);
        builder.Property(invoice => invoice.CreatedAt).IsRequired();
        builder.Property(invoice => invoice.UpdatedAt).IsRequired().HasDefaultValueSql("now()");
        builder.Property(invoice => invoice.PaidAt);

        builder.HasIndex(invoice => new { invoice.TenantId, invoice.PeriodYear, invoice.PeriodMonth });
        builder.HasIndex(invoice => new { invoice.LeaseId, invoice.PeriodYear, invoice.PeriodMonth })
            .IsUnique()
            .HasFilter("\"Status\" <> 'Void'");

        builder.HasIndex(invoice => invoice.MeterReadingId)
            .IsUnique()
            .HasFilter("\"MeterReadingID\" IS NOT NULL");

        builder.Ignore(invoice => invoice.DomainEvents);
    }
}
