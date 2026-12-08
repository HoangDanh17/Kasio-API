using Kasio.Infrastructure.Persistence.Auditing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Kasio.Infrastructure.Persistence.Configurations;

public sealed class AuditLogConfiguration : IEntityTypeConfiguration<AuditLog>
{
    public void Configure(EntityTypeBuilder<AuditLog> builder)
    {
        builder.ToTable("AuditLogs");

        builder.HasKey(log => log.Id);
        builder.Property(log => log.Id).ValueGeneratedNever();

        builder.Property(log => log.MessageId).HasMaxLength(128).IsRequired();
        builder.HasIndex(log => log.MessageId).IsUnique();

        builder.Property(log => log.EventType).HasMaxLength(100).IsRequired();
        builder.Property(log => log.ActorUserId).HasMaxLength(100);
        builder.Property(log => log.Payload).HasColumnType("jsonb").IsRequired();
        builder.Property(log => log.RecordedAtUtc).IsRequired();

        builder.HasIndex(log => log.EventType);
        builder.HasIndex(log => log.RecordedAtUtc);
    }
}
