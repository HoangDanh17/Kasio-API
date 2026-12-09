using Kasio.Domain.Listings;
using Kasio.Domain.Tenants;
using Kasio.Domain.Users;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Kasio.Infrastructure.Persistence.Configurations;

public sealed class ViewingRequestConfiguration : IEntityTypeConfiguration<ViewingRequest>
{
    public void Configure(EntityTypeBuilder<ViewingRequest> builder)
    {
        builder.ToTable("ViewingRequests");
        builder.HasKey(request => request.Id);

        builder.Property(request => request.Id)
            .HasColumnName("ViewingRequestID")
            .HasConversion(id => id.Value, value => new ViewingRequestId(value))
            .ValueGeneratedNever();

        builder.Property(request => request.TenantId)
            .HasColumnName("TenantID")
            .HasConversion(id => id.Value, value => new TenantId(value));

        builder.Property(request => request.ListingId)
            .HasColumnName("ListingID")
            .HasConversion(id => id.Value, value => new ListingId(value));

        builder.Property(request => request.HandledByUserId)
            .HasColumnName("HandledByUserID")
            .HasConversion(
                id => id == null ? (Guid?)null : id.Value.Value,
                value => value == null ? null : new UserId(value.Value));

        builder.Property(request => request.SeekerName).IsRequired().HasMaxLength(200);
        builder.Property(request => request.SeekerPhone).IsRequired().HasMaxLength(20);
        builder.Property(request => request.Message).HasMaxLength(1000);
        builder.Property(request => request.DesiredAt);
        builder.Property(request => request.Status)
            .HasConversion<string>()
            .HasMaxLength(30)
            .HasDefaultValue(ViewingRequestStatus.New);
        builder.Property(request => request.CreatedAt).IsRequired();
        builder.Property(request => request.UpdatedAt).IsRequired().HasDefaultValueSql("now()");

        builder.HasOne<Tenant>().WithMany().HasForeignKey(request => request.TenantId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Listing>().WithMany().HasForeignKey(request => request.ListingId)
            .OnDelete(DeleteBehavior.Cascade);
        builder.HasOne<User>().WithMany().HasForeignKey(request => request.HandledByUserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(request => new { request.TenantId, request.Status, request.CreatedAt });
        builder.HasIndex(request => request.ListingId);
        builder.Ignore(request => request.DomainEvents);
    }
}
