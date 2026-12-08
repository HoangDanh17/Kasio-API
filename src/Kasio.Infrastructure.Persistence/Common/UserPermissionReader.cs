using Kasio.Application.Common.Interfaces;
using Kasio.Contracts.User;
using Kasio.Domain.Permissions;
using Kasio.Domain.Users;
using Microsoft.EntityFrameworkCore;

namespace Kasio.Infrastructure.Persistence.Common;

public sealed class UserPermissionReader(KasioDbContext db) : IUserPermissionReader
{
    private static readonly IReadOnlySet<string> NoPermissions = new HashSet<string>(StringComparer.Ordinal);

    public async Task<IReadOnlyList<UserPermissionStateResponse>?> GetStatesAsync(
        UserId userId, CancellationToken cancellationToken = default)
    {
        var (states, _) = await LoadAsync(userId, cancellationToken);
        return states;
    }

    public async Task<IReadOnlySet<string>> GetEffectivePermissionCodesAsync(
        UserId userId, CancellationToken cancellationToken = default)
    {
        var (states, isActive) = await LoadAsync(userId, cancellationToken);

        // Tài khoản bị khóa mất hiệu lực ngay cả khi access token còn hạn (BRD 3.4, AC-RBAC-03).
        if (states is null || !isActive)
            return NoPermissions;

        return states
            .Where(state => state.HasPermission)
            .Select(state => state.Name)
            .ToHashSet(StringComparer.Ordinal);
    }

    private async Task<(IReadOnlyList<UserPermissionStateResponse>? States, bool IsActive)> LoadAsync(
        UserId userId, CancellationToken cancellationToken)
    {
        var user = await db.Users.AsNoTracking()
            .Where(u => u.Id == userId)
            .Select(u => new { u.RoleId, u.IsActive })
            .FirstOrDefaultAsync(cancellationToken);

        if (user is null)
            return (null, false);

        // Một query duy nhất cho toàn bộ quyền: FromRole + override được dịch thành
        // EXISTS/subquery, thay vì 3 query riêng như trước.
        var rows = await db.Permissions.AsNoTracking()
            .Select(p => new
            {
                p.Id,
                p.Name,
                FromRole = db.Roles
                    .Where(r => r.Id == user.RoleId)
                    .SelectMany(r => r.Permissions)
                    .Any(rp => rp.Id == p.Id),
                Override = db.Set<UserPermission>()
                    .Where(up => up.UserId == userId && up.PermissionId == p.Id)
                    .Select(up => (bool?)up.IsGranted)
                    .FirstOrDefault()
            })
            .OrderBy(row => row.Name)
            .ToListAsync(cancellationToken);

        var states = rows
            .Select(row =>
            {
                var hasOverride = row.Override is not null;
                var isGranted = row.Override.GetValueOrDefault();

                var setting = !hasOverride ? "Inherit" : isGranted ? "Allow" : "Deny";
                var hasPermission = row.Override ?? row.FromRole;

                return new UserPermissionStateResponse(
                    row.Id.Value,
                    row.Name,
                    PermissionCatalog.DisplayNames.GetValueOrDefault(row.Name, row.Name),
                    row.FromRole,
                    setting,
                    hasPermission);
            })
            .ToList();

        return (states, user.IsActive);
    }
}
