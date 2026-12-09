using Kasio.Domain.Notifications;
using Kasio.Domain.Tenants;
using Kasio.Domain.Users;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Kasio.Infrastructure.Persistence.Configurations;

public sealed class NotificationConfiguration : IEntityTypeConfiguration<Notification>
{
    public void Configure(EntityTypeBuilder<Notification> builder)
    {
        builder.ToTable("Notifications");
        builder.HasKey(notification => notification.Id);

        builder.Property(notification => notification.Id)
            .HasColumnName("NotificationID")
            .HasConversion(id => id.Value, value => new NotificationId(value))
            .ValueGeneratedNever();

        builder.Property(notification => notification.UserId)
            .HasColumnName("UserID")
            .HasConversion(id => id.Value, value => new UserId(value));

        builder.Property(notification => notification.TenantId)
            .HasColumnName("TenantID")
            .HasConversion(
                id => id == null ? (Guid?)null : id.Value.Value,
                value => value == null ? null : new TenantId(value.Value));

        builder.HasOne<User>().WithMany()
            .HasForeignKey(notification => notification.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne<Tenant>().WithMany()
            .HasForeignKey(notification => notification.TenantId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(notification => notification.Type).IsRequired().HasMaxLength(60);
        builder.Property(notification => notification.Title).IsRequired().HasMaxLength(200);
        builder.Property(notification => notification.Body).IsRequired().HasMaxLength(2000);
        builder.Property(notification => notification.Link).HasMaxLength(300);
        builder.Property(notification => notification.IsRead).IsRequired().HasDefaultValue(false);
        builder.Property(notification => notification.CreatedAt).IsRequired();
        builder.Property(notification => notification.ReadAt);

        builder.HasIndex(notification => new { notification.UserId, notification.IsRead, notification.CreatedAt });
        builder.Ignore(notification => notification.DomainEvents);
    }
}
