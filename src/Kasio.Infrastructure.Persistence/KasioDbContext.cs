using Kasio.Domain.Permissions;
using Kasio.Domain.Properties;
using Kasio.Domain.Roles;
using Kasio.Domain.Tenants;
using Kasio.Domain.Invoices;
using Kasio.Domain.Leases;
using Kasio.Domain.ConditionReports;
using Kasio.Domain.Listings;
using Kasio.Domain.MeterReadings;
using Kasio.Domain.Notifications;
using Kasio.Domain.Tickets;
using Kasio.Domain.Rooms;
using Kasio.Domain.Users;
using Kasio.Infrastructure.Persistence.Auditing;
using Microsoft.EntityFrameworkCore;

namespace Kasio.Infrastructure.Persistence;

public class KasioDbContext(DbContextOptions<KasioDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();

    public DbSet<Role> Roles => Set<Role>();

    public DbSet<Tenant> Tenants => Set<Tenant>();

    public DbSet<Property> Properties => Set<Property>();

    public DbSet<Room> Rooms => Set<Room>();

    public DbSet<Lease> Leases => Set<Lease>();
    public DbSet<LeaseTemplate> LeaseTemplates => Set<LeaseTemplate>();
    public DbSet<LeaseVersion> LeaseVersions => Set<LeaseVersion>();
    public DbSet<LeaseRevision> LeaseRevisions => Set<LeaseRevision>();
    public DbSet<LeaseSignature> LeaseSignatures => Set<LeaseSignature>();
    public DbSet<Invoice> Invoices => Set<Invoice>();
    public DbSet<Notification> Notifications => Set<Notification>();
    public DbSet<ConditionReport> ConditionReports => Set<ConditionReport>();
    public DbSet<MeterReading> MeterReadings => Set<MeterReading>();
    public DbSet<Listing> Listings => Set<Listing>();
    public DbSet<ListingRevision> ListingRevisions => Set<ListingRevision>();
    public DbSet<ListingPhoto> ListingPhotos => Set<ListingPhoto>();
    public DbSet<ViewingRequest> ViewingRequests => Set<ViewingRequest>();
    public DbSet<Ticket> Tickets => Set<Ticket>();
    public DbSet<TicketMessage> TicketMessages => Set<TicketMessage>();

    public DbSet<Permission> Permissions => Set<Permission>();

    public DbSet<UserPermission> UserPermissions => Set<UserPermission>();

    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(KasioDbContext).Assembly);
    }
}
