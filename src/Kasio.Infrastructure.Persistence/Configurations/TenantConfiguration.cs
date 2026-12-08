using Kasio.Domain.Tenants;
using Kasio.Domain.Users;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Kasio.Infrastructure.Persistence.Configurations;

public sealed class TenantConfiguration : IEntityTypeConfiguration<Tenant>
{
    public void Configure(EntityTypeBuilder<Tenant> builder)
    {
        builder.ToTable("Tenants");

        builder.HasKey(t => t.Id);

        builder.Property(t => t.Id)
            .HasColumnName("TenantID")
            .HasConversion(id => id.Value, value => new TenantId(value))
            .ValueGeneratedNever();

        builder.Property(t => t.Name).IsRequired().HasMaxLength(200);

        // Nullable: tenant có thể tồn tại trước khi Owner được tạo (admin tạo hộ).
        builder.Property(t => t.OwnerUserId)
            .HasColumnName("OwnerUserID")
            .HasConversion(
                id => id.HasValue ? id.Value.Value : (Guid?)null,
                value => value.HasValue ? new UserId(value.Value) : (UserId?)null);

        // Không đặt FK tới Users ở đây: Users.TenantID đã có FK tới Tenants, thêm chiều này
        // tạo chu trình khi insert Tenant + Owner trong cùng một lần lưu. Tính toàn vẹn của
        // OwnerUserID do luồng nghiệp vụ bảo đảm (owner tạo trong cùng transaction), DB giữ unique index.
        builder.HasIndex(t => t.OwnerUserId).IsUnique();

        builder.Property(t => t.Status)
            .HasConversion<string>()
            .HasMaxLength(20)
            .HasDefaultValue(TenantStatus.Active);

        builder.Property(t => t.StatusReason).HasMaxLength(500);
        builder.Property(t => t.AutoApprove).HasDefaultValue(false);
        builder.Property(t => t.CreatedAt).IsRequired();
        builder.Property(t => t.UpdatedAt).IsRequired().HasDefaultValueSql("now()");

        builder.Ignore(t => t.DomainEvents);
    }
}
