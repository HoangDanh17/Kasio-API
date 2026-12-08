using Kasio.Domain.Leases;
using Kasio.Domain.Rooms;
using Kasio.Domain.Tenants;
using Kasio.Domain.Users;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Kasio.Infrastructure.Persistence.Configurations;

public sealed class LeaseConfiguration : IEntityTypeConfiguration<Lease>
{
    public void Configure(EntityTypeBuilder<Lease> builder)
    {
        builder.ToTable("Leases");
        builder.HasKey(lease => lease.Id);

        builder.Property(lease => lease.Id)
            .HasColumnName("LeaseID")
            .HasConversion(id => id.Value, value => new LeaseId(value))
            .ValueGeneratedNever();

        ConfigureIds(builder);
        ConfigureRenter(builder);
        ConfigureTerms(builder);
        ConfigureState(builder);
        ConfigureRelationships(builder);
        ConfigureIndexes(builder);

        builder.Ignore(lease => lease.DomainEvents);
    }

    private static void ConfigureIds(EntityTypeBuilder<Lease> builder)
    {
        builder.Property(lease => lease.TenantId)
            .HasColumnName("TenantID")
            .HasConversion(id => id.Value, value => new TenantId(value));

        builder.Property(lease => lease.RoomId)
            .HasColumnName("RoomID")
            .HasConversion(id => id.Value, value => new RoomId(value));

        builder.Property(lease => lease.RepresentativeUserId)
            .HasColumnName("RepresentativeUserID")
            .HasConversion(
                id => id.HasValue ? id.Value.Value : (Guid?)null,
                value => value.HasValue ? new UserId(value.Value) : (UserId?)null);

        builder.Property(lease => lease.TemplateId)
            .HasConversion(id => id.Value, value => new LeaseTemplateId(value));
    }

    private static void ConfigureRenter(EntityTypeBuilder<Lease> builder)
    {
        builder.Property(lease => lease.RenterFullName).IsRequired().HasMaxLength(200);
        builder.Property(lease => lease.RenterEmail).IsRequired().HasMaxLength(256);
        builder.Property(lease => lease.RenterPhone).IsRequired().HasMaxLength(20);
        builder.Property(lease => lease.RenterAddress).IsRequired().HasMaxLength(500);
        builder.Property(lease => lease.RenterGender).HasConversion<string>().HasMaxLength(20);
        builder.Property(lease => lease.RenterDob).IsRequired();
    }

    private static void ConfigureTerms(EntityTypeBuilder<Lease> builder)
    {
        builder.Property(lease => lease.StartDate).IsRequired();
        builder.Property(lease => lease.EndDate).IsRequired();
        builder.Property(lease => lease.Rent).IsRequired();
        builder.Property(lease => lease.Deposit).IsRequired();
        builder.Property(lease => lease.BillingCycle).IsRequired().HasMaxLength(50);
        builder.Property(lease => lease.PaymentDueDay).IsRequired();
        builder.Property(lease => lease.CurrentRevisionNo).IsRequired();
    }

    private static void ConfigureState(EntityTypeBuilder<Lease> builder)
    {
        builder.Property(lease => lease.Status).HasConversion<string>().HasMaxLength(30);
        builder.Property(lease => lease.Version).IsConcurrencyToken();
        builder.Property(lease => lease.HandoverAt);
        builder.Property(lease => lease.TerminatedAt);
        builder.Property(lease => lease.TerminationReason).HasMaxLength(1000);
        builder.Property(lease => lease.InvitationTokenHash).HasMaxLength(128);
        builder.Property(lease => lease.InvitationExpiresAt);
        builder.Property(lease => lease.InvitationUsedAt);
        builder.Property(lease => lease.CreatedAt).IsRequired();
        builder.Property(lease => lease.UpdatedAt).IsRequired().HasDefaultValueSql("now()");
    }

    private static void ConfigureRelationships(EntityTypeBuilder<Lease> builder)
    {
        builder.HasOne<Tenant>().WithMany()
            .HasForeignKey(lease => lease.TenantId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Room>().WithMany()
            .HasForeignKey(lease => lease.RoomId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<LeaseTemplate>().WithMany()
            .HasForeignKey(lease => lease.TemplateId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<User>().WithMany()
            .HasForeignKey(lease => lease.RepresentativeUserId)
            .OnDelete(DeleteBehavior.Restrict);
    }

    private static void ConfigureIndexes(EntityTypeBuilder<Lease> builder)
    {
        // BR-10/FR-LSE-10: một Room tối đa một Lease Active.
        builder.HasIndex(lease => lease.RoomId)
            .HasDatabaseName("IX_Leases_RoomID_Active")
            .IsUnique()
            .HasFilter("\"Status\" = 'Active'");

        builder.HasIndex(lease => new { lease.TenantId, lease.Status });
        builder.HasIndex(lease => lease.RepresentativeUserId);
        builder.HasIndex(lease => lease.InvitationTokenHash).IsUnique();
        builder.HasIndex(lease => lease.RenterEmail);
    }
}
