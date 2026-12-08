using Kasio.Domain.Repositories;
using Kasio.Domain.Roles;
using Kasio.Domain.Tenants;
using Microsoft.EntityFrameworkCore;

namespace Kasio.Infrastructure.Persistence.Repositories;

public sealed class RoleRepository(KasioDbContext dbContext) : IRoleRepository
{
    public Task AddAsync(Role role, CancellationToken cancellationToken = default)
    {
        dbContext.Roles.Add(role);
        return Task.CompletedTask;
    }

    public Task DeleteAsync(Role role, CancellationToken cancellationToken = default)
    {
        dbContext.Roles.Remove(role);
        return Task.CompletedTask;
    }

    public async Task<IReadOnlyList<Role>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await dbContext.Roles
            .Include(r => r.Permissions)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Role>> GetForTenantAsync(
        TenantId tenantId, CancellationToken cancellationToken = default)
    {
        // Role hệ thống (TenantID NULL) dùng chung; role tùy chỉnh chỉ thuộc tenant hiện tại.
        // Role tùy chỉnh cũ còn TenantID NULL bị ẩn khỏi tenant, chỉ Platform Admin thấy.
        return await dbContext.Roles
            .Include(r => r.Permissions)
            .Where(r => r.TenantId == tenantId
                || (r.TenantId == null && RoleNames.SystemRoleNames.Contains(r.Name)))
            .ToListAsync(cancellationToken);
    }

    public Task<Role?> GetByIdAsync(RoleId id, CancellationToken cancellationToken = default)
    {
        return dbContext.Roles
            .Include(r => r.Permissions)
            .FirstOrDefaultAsync(r => r.Id == id, cancellationToken);
    }
    public Task<Role?> GetByNameAsync(string name, CancellationToken cancellationToken = default)
    {
        return dbContext.Roles
         .Include(r => r.Permissions)
         .FirstOrDefaultAsync(r => r.Name == name.Trim(), cancellationToken);
    }

    public Task<Role?> GetByNameForTenantAsync(
        string name, TenantId tenantId, CancellationToken cancellationToken = default)
    {
        var normalizedName = name.Trim();

        return dbContext.Roles
            .Include(r => r.Permissions)
            .FirstOrDefaultAsync(
                r => r.TenantId == tenantId && r.Name == normalizedName,
                cancellationToken);
    }
}
