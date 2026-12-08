using Kasio.Domain.Tenants;
using Kasio.Domain.Tickets;
using Kasio.Domain.Users;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Kasio.Infrastructure.Persistence.Configurations;

public sealed class TicketMessageConfiguration : IEntityTypeConfiguration<TicketMessage>
{
    public void Configure(EntityTypeBuilder<TicketMessage> builder)
    {
        builder.ToTable("TicketMessages");
        builder.HasKey(message => message.Id);

        builder.Property(message => message.Id)
            .HasColumnName("TicketMessageID")
            .HasConversion(id => id.Value, value => new TicketMessageId(value))
            .ValueGeneratedNever();

        builder.Property(message => message.TenantId)
            .HasColumnName("TenantID")
            .HasConversion(id => id.Value, value => new TenantId(value));

        builder.Property(message => message.TicketId)
            .HasColumnName("TicketID")
            .HasConversion(id => id.Value, value => new TicketId(value));

        builder.Property(message => message.SenderUserId)
            .HasColumnName("SenderUserID")
            .HasConversion(id => id.Value, value => new UserId(value));

        builder.HasOne<Tenant>().WithMany()
            .HasForeignKey(message => message.TenantId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<Ticket>().WithMany()
            .HasForeignKey(message => message.TicketId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne<User>().WithMany()
            .HasForeignKey(message => message.SenderUserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(message => message.Body).IsRequired().HasMaxLength(2000);
        builder.Property(message => message.CreatedAt).IsRequired();

        builder.HasIndex(message => new { message.TicketId, message.CreatedAt });

        builder.Ignore(message => message.DomainEvents);
    }
}
