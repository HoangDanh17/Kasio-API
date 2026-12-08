using Kasio.Domain.Properties;
using Kasio.Domain.Repositories;
using Kasio.Application.Common;
using Kasio.Domain.Rooms;
using Kasio.Domain.Tenants;
using Microsoft.EntityFrameworkCore;

namespace Kasio.Infrastructure.Persistence.Repositories;

public sealed class RoomRepository(KasioDbContext dbContext) : IRoomRepository
{
    public Task AddAsync(Room room, CancellationToken cancellationToken = default)
    {
        dbContext.Rooms.Add(room);
        return Task.CompletedTask;
    }

    public Task<bool> CodeExistsAsync(
        TenantId tenantId, PropertyId propertyId, string code,
        CancellationToken cancellationToken = default)
    {
        var normalizedCode = code.Trim();

        return dbContext.Rooms
            .AsNoTracking()
            .AnyAsync(
                room => room.TenantId == tenantId
                    && room.PropertyId == propertyId
                    && room.Code == normalizedCode,
                cancellationToken);
    }

    public Task<Room?> GetByIdForTenantAsync(
        RoomId id, TenantId tenantId, CancellationToken cancellationToken = default)
    {
        // Tracking để UpdateRoom có thể lưu thay đổi qua UnitOfWork.
        return dbContext.Rooms
            .FirstOrDefaultAsync(
                room => room.Id == id && room.TenantId == tenantId,
                cancellationToken);
    }

    public async Task<IReadOnlyList<Room>> GetPageByPropertyAsync(
        TenantId tenantId, PropertyId propertyId, string? search, RoomStatus? status,
        int page, int pageSize, CancellationToken cancellationToken = default)
    {
        return await FilterByProperty(tenantId, propertyId, search, status)
            .OrderBy(room => room.Code)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);
    }

    public Task<int> CountByPropertyAsync(
        TenantId tenantId, PropertyId propertyId, string? search, RoomStatus? status,
        CancellationToken cancellationToken = default)
    {
        return FilterByProperty(tenantId, propertyId, search, status)
            .CountAsync(cancellationToken);
    }

    private IQueryable<Room> FilterByProperty(
        TenantId tenantId, PropertyId propertyId, string? search, RoomStatus? status)
    {
        var query = dbContext.Rooms
            .AsNoTracking()
            .Where(room => room.TenantId == tenantId && room.PropertyId == propertyId);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = SearchText.ContainsPattern(search);
            query = query.Where(room =>
                EF.Functions.ILike(EF.Functions.Unaccent(room.Code), term));
        }

        if (status is { } roomStatus)
            query = query.Where(room => room.Status == roomStatus);

        return query;
    }
}
