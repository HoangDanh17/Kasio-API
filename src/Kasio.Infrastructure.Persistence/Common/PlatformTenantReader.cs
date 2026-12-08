using Kasio.Application.Common;
using Kasio.Application.Common.Interfaces;
using Kasio.Application.Common.ReadModels;
using Kasio.Domain.Properties;
using Kasio.Domain.Rooms;
using Kasio.Domain.Tenants;
using Kasio.Domain.Users;
using Microsoft.EntityFrameworkCore;

namespace Kasio.Infrastructure.Persistence.Common;

public sealed class PlatformTenantReader(KasioDbContext db) : IPlatformTenantReader
{
    public async Task<(IReadOnlyList<PlatformTenantRow> Items, int TotalCount)> GetAsync(
        string? search,
        string? status,
        bool? hasOwner,
        DateTime? createdFrom,
        DateTime? createdTo,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        var tenants = ApplyFilters(
            db.Tenants.AsNoTracking(), search, status, hasOwner, createdFrom, createdTo);

        var total = await tenants.CountAsync(cancellationToken);

        var pageTenants = tenants
            .OrderByDescending(tenant => tenant.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize);

        var rows = await (
                from tenant in pageTenants
                join owner in db.Users.AsNoTracking()
                    on tenant.OwnerUserId equals (UserId?)owner.Id into owners
                from owner in owners.DefaultIfEmpty()
                select new TenantListRow(
                    tenant.Id.Value,
                    tenant.Name,
                    tenant.Status,
                    tenant.CreatedAt,
                    owner == null ? null : owner.FullName,
                    owner == null ? null : owner.Email))
            .ToListAsync(cancellationToken);

        var propertyCounts = await GetPropertyCountsAsync(
            rows.Select(row => new TenantId(row.TenantId)).ToList(), cancellationToken);

        var items = rows
            .Select(row => new PlatformTenantRow(
                row.TenantId,
                row.Name,
                row.Status.ToString(),
                row.CreatedAt,
                row.OwnerName,
                row.OwnerEmail,
                propertyCounts.GetValueOrDefault(row.TenantId)))
            .ToList();

        return (items, total);
    }

    private IQueryable<Tenant> ApplyFilters(
        IQueryable<Tenant> tenants,
        string? search,
        string? status,
        bool? hasOwner,
        DateTime? createdFrom,
        DateTime? createdTo)
    {
        if (!string.IsNullOrWhiteSpace(search))
        {
            var pattern = SearchText.ContainsPattern(search);
            tenants = tenants.Where(tenant =>
                EF.Functions.ILike(EF.Functions.Unaccent(tenant.Name), pattern)
                || db.Users.Any(owner => (UserId?)owner.Id == tenant.OwnerUserId
                    && (EF.Functions.ILike(EF.Functions.Unaccent(owner.FullName), pattern)
                        || EF.Functions.ILike(EF.Functions.Unaccent(owner.Email), pattern))));
        }

        if (!string.IsNullOrWhiteSpace(status)
            && Enum.TryParse<TenantStatus>(status, ignoreCase: true, out var parsedStatus))
        {
            tenants = tenants.Where(tenant => tenant.Status == parsedStatus);
        }

        if (hasOwner is { } ownerFilter)
        {
            tenants = ownerFilter
                ? tenants.Where(tenant => tenant.OwnerUserId != null)
                : tenants.Where(tenant => tenant.OwnerUserId == null);
        }

        if (createdFrom is { } from)
        {
            var fromUtc = DateTime.SpecifyKind(from.Date, DateTimeKind.Utc);
            tenants = tenants.Where(tenant => tenant.CreatedAt >= fromUtc);
        }

        if (createdTo is { } to)
        {
            var exclusiveEnd = DateTime.SpecifyKind(to.Date.AddDays(1), DateTimeKind.Utc);
            tenants = tenants.Where(tenant => tenant.CreatedAt < exclusiveEnd);
        }

        return tenants;
    }

    private async Task<Dictionary<Guid, int>> GetPropertyCountsAsync(
        IReadOnlyList<TenantId> tenantIds, CancellationToken cancellationToken)
    {
        var properties = await db.Properties.AsNoTracking()
            .Where(property => tenantIds.Contains(property.TenantId))
            .Select(property => new { property.TenantId, property.Id })
            .ToListAsync(cancellationToken);

        return properties
            .GroupBy(property => property.TenantId.Value)
            .ToDictionary(group => group.Key, group => group.Count());
    }

    private sealed record TenantListRow(
        Guid TenantId,
        string Name,
        TenantStatus Status,
        DateTime CreatedAt,
        string? OwnerName,
        string? OwnerEmail);

    public async Task<PlatformTenantDetailRow?> GetDetailAsync(
        Guid tenantId, CancellationToken cancellationToken = default)
    {
        var tenant = await (
                from item in db.Tenants.AsNoTracking()
                join owner in db.Users.AsNoTracking()
                    on item.OwnerUserId equals (UserId?)owner.Id into owners
                from owner in owners.DefaultIfEmpty()
                where item.Id == new TenantId(tenantId)
                select new
                {
                    Id = item.Id.Value,
                    item.Name,
                    Status = item.Status.ToString(),
                    item.CreatedAt,
                    OwnerName = owner == null ? null : owner.FullName,
                    OwnerEmail = owner == null ? null : owner.Email,
                })
            .FirstOrDefaultAsync(cancellationToken);

        if (tenant is null)
            return null;

        var properties = await GetPropertiesAsync(tenantId, cancellationToken);

        return new PlatformTenantDetailRow(
            tenant.Id,
            tenant.Name,
            tenant.Status,
            tenant.CreatedAt,
            tenant.OwnerName,
            tenant.OwnerEmail,
            properties
                .Select(property => new PlatformTenantPropertyRow(
                    property.Id,
                    property.Name,
                    property.Address,
                    property.Province,
                    property.Ward,
                    property.Status,
                    property.Amenities,
                    property.Rules,
                    property.Notes,
                    property.RoomCount,
                    property.OccupiedRoomCount))
                .ToList());
    }

    private async Task<IReadOnlyList<PlatformTenantPropertyRow>> GetPropertiesAsync(
        Guid tenantId, CancellationToken cancellationToken)
    {
        var targetTenantId = new TenantId(tenantId);

        var properties = await db.Properties.AsNoTracking()
            .Where(property => property.TenantId == targetTenantId)
            .OrderBy(property => property.Name)
            .Select(property => new
            {
                property.Id,
                property.Name,
                property.Address,
                property.Province,
                property.Ward,
                Status = property.Status.ToString(),
                property.Amenities,
                property.Rules,
                property.Notes,
                RoomCount = db.Rooms.Count(room => room.PropertyId == property.Id),
                OccupiedRoomCount = db.Rooms.Count(room =>
                    room.PropertyId == property.Id
                    && (room.Status == RoomStatus.Occupied || room.Status == RoomStatus.Ending)),
            })
            .ToListAsync(cancellationToken);

        return properties
            .Select(property => new PlatformTenantPropertyRow(
                property.Id.Value,
                property.Name,
                property.Address,
                property.Province,
                property.Ward,
                property.Status,
                property.Amenities,
                property.Rules,
                property.Notes,
                property.RoomCount,
                property.OccupiedRoomCount))
            .ToList();
    }
}
