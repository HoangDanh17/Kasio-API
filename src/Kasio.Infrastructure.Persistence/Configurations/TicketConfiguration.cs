#pragma warning disable MA0051
using Kasio.Domain.Leases;
using Kasio.Domain.Rooms;
using Kasio.Domain.Tenants;
using Kasio.Domain.Tickets;
using Kasio.Domain.Users;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Kasio.Infrastructure.Persistence.Configurations;

public sealed class TicketConfiguration : IEntityTypeConfiguration<Ticket>
{
    public void Configure(EntityTypeBuilder<Ticket> builder)
    {
        builder.ToTable("Tickets");
        builder.HasKey(ticket => ticket.Id);

        builder.Property(ticket => ticket.Id)
            .HasColumnName("TicketID")
            .HasConversion(id => id.Value, value => new TicketId(value))
            .ValueGeneratedNever();

        builder.Property(ticket => ticket.TenantId)
            .HasColumnName("TenantID")
            .HasConversion(id => id.Value, value => new TenantId(value));

        builder.Property(ticket => ticket.RoomId)
            .HasColumnName("RoomID")
            .HasConversion(id => id.Value, value => new RoomId(value));

        builder.Property(ticket => ticket.LeaseId)
            .HasColumnName("LeaseID")
            .HasConversion(id => id.Value, value => new LeaseId(value));

        builder.Property(ticket => ticket.RequesterUserId)
            .HasColumnName("RequesterUserID")
            .HasConversion(id => id.Value, value => new UserId(value));

        builder.HasOne<Tenant>().WithMany()
            .HasForeignKey(ticket => ticket.TenantId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<Room>().WithMany()
            .HasForeignKey(ticket => ticket.RoomId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<Lease>().WithMany()
            .HasForeignKey(ticket => ticket.LeaseId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<User>().WithMany()
            .HasForeignKey(ticket => ticket.RequesterUserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(ticket => ticket.RoomCode).IsRequired().HasMaxLength(50);
        builder.Property(ticket => ticket.Title).IsRequired().HasMaxLength(200);
        builder.Property(ticket => ticket.Description).IsRequired().HasMaxLength(4000);

        builder.Property(ticket => ticket.Priority)
            .HasConversion<string>()
            .HasMaxLength(20)
            .HasDefaultValue(TicketPriority.Normal);

        builder.Property(ticket => ticket.Status)
            .HasConversion<string>()
            .HasMaxLength(20)
            .HasDefaultValue(TicketStatus.Open);

        builder.Property(ticket => ticket.CreatedAt).IsRequired();
        builder.Property(ticket => ticket.UpdatedAt).IsRequired().HasDefaultValueSql("now()");
        builder.Property(ticket => ticket.ResolvedAt);

        builder.HasIndex(ticket => new { ticket.TenantId, ticket.Status, ticket.CreatedAt });
        builder.HasIndex(ticket => new { ticket.RequesterUserId, ticket.CreatedAt });

        builder.Ignore(ticket => ticket.DomainEvents);
    }
}
