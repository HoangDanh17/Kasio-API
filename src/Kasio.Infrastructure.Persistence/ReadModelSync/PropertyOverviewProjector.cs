using Kasio.Application.Common.Interfaces;
using Kasio.Application.Common.ReadModels;
using Kasio.Domain.Properties;
using Kasio.Domain.Roles;
using Kasio.Domain.Rooms;
using Kasio.Domain.Tenants;
using Kasio.Domain.Users;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Kasio.Infrastructure.Persistence.ReadModelSync;

/// <summary>
/// Dựng bản tổng hợp cơ sở từ PostgreSQL: tenant, chủ sở hữu, người đại diện và phòng.
/// Chỉ dùng cho màn hình chi tiết cần ghép nhiều bảng; không dùng cho query đơn giản.
/// </summary>
public sealed class PropertyOverviewProjector(
    KasioDbContext dbContext,
    IPropertyOverviewReadModel readModel,
    ILogger<PropertyOverviewProjector> logger)
{
    public async Task RefreshAsync(Guid propertyId, CancellationToken cancellationToken = default)
    {
        var property = await dbContext.Properties
            .AsNoTracking()
            .FirstOrDefaultAsync(item => item.Id == new PropertyId(propertyId), cancellationToken);

        if (property is null)
        {
            await readModel.DeleteAsync(propertyId, cancellationToken);
            return;
        }

        var tenant = await dbContext.Tenants
            .AsNoTracking()
            .FirstOrDefaultAsync(item => item.Id == property.TenantId, cancellationToken);

        if (tenant is null)
        {
            await readModel.DeleteAsync(propertyId, cancellationToken);
            return;
        }

        var owner = await LoadPersonAsync(tenant.OwnerUserId, cancellationToken);
        var representatives = await LoadRepresentativesAsync(tenant.Id, cancellationToken);
        var rooms = await LoadRoomsAsync(property.Id, cancellationToken);

        await readModel.UpsertAsync(
            new PropertyOverviewReadDocument(
                property.Id.Value,
                tenant.Id.Value,
                tenant.Name,
                tenant.Status.ToString(),
                owner,
                representatives,
                property.Name,
                property.Address,
                property.Province,
                property.Ward,
                property.Status.ToString(),
                property.Amenities,
                property.Rules,
                property.Notes,
                rooms,
                rooms.Count,
                rooms.Count(room => room.Status is nameof(RoomStatus.Occupied) or nameof(RoomStatus.Ending)),
                DateTime.UtcNow),
            cancellationToken);
    }

    public async Task RefreshTenantAsync(
        Guid tenantId, CancellationToken cancellationToken = default)
    {
        var propertyIds = await dbContext.Properties
            .AsNoTracking()
            .Where(property => property.TenantId == new TenantId(tenantId))
            .Select(property => property.Id.Value)
            .ToListAsync(cancellationToken);

        foreach (var propertyId in propertyIds)
            await RefreshAsync(propertyId, cancellationToken);
    }

    public async Task RefreshByRoomAsync(Guid roomId, CancellationToken cancellationToken = default)
    {
        var propertyId = await dbContext.Rooms
            .AsNoTracking()
            .Where(room => room.Id == new RoomId(roomId))
            .Select(room => (Guid?)room.PropertyId.Value)
            .FirstOrDefaultAsync(cancellationToken);

        if (propertyId is { } value)
            await RefreshAsync(value, cancellationToken);
    }

    public async Task RefreshByLeaseAsync(Guid leaseId, CancellationToken cancellationToken = default)
    {
        var roomId = await dbContext.Leases
            .AsNoTracking()
            .Where(lease => lease.Id == new Kasio.Domain.Leases.LeaseId(leaseId))
            .Select(lease => (Guid?)lease.RoomId.Value)
            .FirstOrDefaultAsync(cancellationToken);

        if (roomId is { } value)
            await RefreshByRoomAsync(value, cancellationToken);
    }

    public async Task RefreshByUserAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var tenantId = await dbContext.Users
            .AsNoTracking()
            .Where(user => user.Id == new UserId(userId))
            .Select(user => user.TenantId)
            .FirstOrDefaultAsync(cancellationToken);

        if (tenantId is { } value)
            await RefreshTenantAsync(value.Value, cancellationToken);
    }

    public async Task RebuildAllAsync(CancellationToken cancellationToken = default)
    {
        var propertyIds = await dbContext.Properties
            .AsNoTracking()
            .Select(property => property.Id.Value)
            .ToListAsync(cancellationToken);

        foreach (var propertyId in propertyIds)
            await RefreshAsync(propertyId, cancellationToken);

        logger.LogInformation(
            "Đã dựng {Count} bản tổng hợp cơ sở cho admin.", propertyIds.Count);
    }

    private async Task<PropertyPersonRead?> LoadPersonAsync(
        UserId? userId, CancellationToken cancellationToken)
    {
        if (userId is null)
            return null;

        var user = await dbContext.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(item => item.Id == userId, cancellationToken);

        return user is null ? null : ToPerson(user);
    }

    private async Task<IReadOnlyList<PropertyPersonRead>> LoadRepresentativesAsync(
        TenantId tenantId, CancellationToken cancellationToken)
    {
        var users = await (
                from user in dbContext.Users.AsNoTracking()
                join role in dbContext.Roles.AsNoTracking() on user.RoleId equals role.Id
                where user.TenantId == tenantId
                    && role.Name == RoleNames.Manager
                    && user.IsActive
                orderby user.FullName
                select user)
            .ToListAsync(cancellationToken);

        return users.Select(ToPerson).ToList();
    }

    private async Task<IReadOnlyList<PropertyRoomRead>> LoadRoomsAsync(
        PropertyId propertyId, CancellationToken cancellationToken)
    {
        var rooms = await dbContext.Rooms
            .AsNoTracking()
            .Where(room => room.PropertyId == propertyId)
            .OrderBy(room => room.Code)
            .ToListAsync(cancellationToken);

        return rooms
            .Select(room => new PropertyRoomRead(
                room.Id.Value,
                room.Code,
                room.Status.ToString(),
                room.Rent,
                room.Deposit,
                room.Area))
            .ToList();
    }

    private static PropertyPersonRead ToPerson(User user) =>
        new(user.Id.Value, user.FullName, user.Email, user.PhoneNumber);
}
