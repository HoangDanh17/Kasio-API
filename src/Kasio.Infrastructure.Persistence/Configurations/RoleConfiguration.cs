using Kasio.Domain.Permissions;
using Kasio.Domain.Roles;
using Kasio.Domain.Tenants;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Kasio.Infrastructure.Persistence.Configurations;

public sealed class RoleConfiguration : IEntityTypeConfiguration<Role>
{
    public void Configure(EntityTypeBuilder<Role> builder)
    {
        builder.ToTable("Roles");

        builder.HasKey(r => r.Id);

        builder.Property(r => r.Id)
           .HasColumnName("RoleID")
           .HasConversion(id => id.Value, value => new RoleId(value))
           .ValueGeneratedNever();

        builder.Property(r => r.Name)
            .HasColumnName("RoleName")
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(r => r.TenantId)
            .HasColumnName("TenantID")
            .HasConversion(
                id => id.HasValue ? id.Value.Value : (Guid?)null,
                value => value.HasValue ? new TenantId(value.Value) : (TenantId?)null);

        builder.HasIndex(r => r.TenantId);

        // Role hệ thống (TenantID NULL) unique theo tên; role tùy chỉnh unique trong từng tenant.
        // Dùng partial unique index vì Postgres coi nhiều NULL là khác nhau.
        builder.HasIndex(r => r.Name)
            .HasDatabaseName("IX_Roles_RoleName_System")
            .IsUnique()
            .HasFilter("\"TenantID\" IS NULL");

        builder.HasIndex(r => new { r.TenantId, r.Name })
            .HasDatabaseName("IX_Roles_TenantID_RoleName")
            .IsUnique()
            .HasFilter("\"TenantID\" IS NOT NULL");

        builder.HasMany(r => r.Permissions)
            .WithMany()
            .UsingEntity<Dictionary<string, object>>(
                "Role_Permission",
                right => right
                    .HasOne<Permission>()
                    .WithMany()
                    .HasForeignKey("PermissionID")
                    .OnDelete(DeleteBehavior.Restrict),
                left => left
                    .HasOne<Role>()
                    .WithMany()
                    .HasForeignKey("RoleID")
                    .OnDelete(DeleteBehavior.Cascade),
                join =>
                {
                    join.ToTable("Role_Permission");
                    join.HasKey("RoleID", "PermissionID");
                    join.HasIndex("PermissionID");
                });

        builder.Navigation(r => r.Permissions)
            .UsePropertyAccessMode(PropertyAccessMode.Field);

        builder.Ignore(r => r.DomainEvents);
    }
}
