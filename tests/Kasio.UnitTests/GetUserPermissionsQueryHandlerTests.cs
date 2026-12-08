using ErrorOr;
using Kasio.Application.Common.Interfaces;
using Kasio.Application.Permissions.Queries.GetUserPermissions;
using Kasio.Contracts.User;
using Kasio.Domain.Repositories;
using Kasio.Domain.Roles;
using Kasio.Domain.Tenants;
using Kasio.Domain.Users;
using Xunit;

namespace Kasio.UnitTests;

public sealed class GetUserPermissionsQueryHandlerTests
{
    [Fact]
    public async Task Returns_not_found_for_user_in_another_tenant()
    {
        var (actor, target, roles) = CreateUsersInDifferentTenants();
        var reader = new FakePermissionReader();
        var handler = CreateHandler(reader, actor, target, roles);

        var result = await handler.Handle(
            new GetUserPermissionsQuery(target.Id.Value, actor.Id.Value), CancellationToken.None);

        Assert.True(result.IsError);
        Assert.Equal("User.NotFound", result.FirstError.Code);
        Assert.Equal(0, reader.Calls);
    }

    [Fact]
    public async Task Returns_states_for_user_in_same_tenant()
    {
        var tenantId = TenantId.New();
        var (actor, target, roles) = CreateUsersInSameTenant(tenantId);
        var reader = new FakePermissionReader();
        var handler = CreateHandler(reader, actor, target, roles);

        var result = await handler.Handle(
            new GetUserPermissionsQuery(target.Id.Value, actor.Id.Value), CancellationToken.None);

        Assert.False(result.IsError);
        Assert.Single(result.Value);
        Assert.Equal(1, reader.Calls);
    }

    [Fact]
    public async Task User_without_tenant_can_read_own_permissions()
    {
        var renterRole = Role.CreateSystem(RoleNames.Renter).Value;
        var user = CreateUser(renterRole.Id);
        var reader = new FakePermissionReader();
        var handler = CreateHandler(reader, user, user, [renterRole]);

        var result = await handler.Handle(
            new GetUserPermissionsQuery(user.Id.Value, user.Id.Value), CancellationToken.None);

        Assert.False(result.IsError);
        Assert.Equal(1, reader.Calls);
    }

    [Fact]
    public async Task Platform_admin_can_read_user_in_any_tenant()
    {
        var targetTenant = TenantId.New();
        var adminRole = Role.CreateSystem(RoleNames.Admin).Value;
        var renterRole = Role.CreateSystem(RoleNames.Renter).Value;
        var admin = CreateUser(adminRole.Id);
        var target = CreateUser(renterRole.Id, targetTenant);
        var reader = new FakePermissionReader();
        var handler = CreateHandler(reader, admin, target, [adminRole, renterRole]);

        var result = await handler.Handle(
            new GetUserPermissionsQuery(target.Id.Value, admin.Id.Value), CancellationToken.None);

        Assert.False(result.IsError);
        Assert.Equal(1, reader.Calls);
    }

    private static GetUserPermissionsQueryHandler CreateHandler(
        FakePermissionReader reader,
        User actor,
        User target,
        IReadOnlyList<Role> roles) =>
        new(
            reader,
            new FakeUserRepository([actor, target]),
            new FakeRoleRepository(roles));

    private static (User Actor, User Target, IReadOnlyList<Role> Roles) CreateUsersInDifferentTenants()
    {
        var ownerRole = Role.CreateSystem(RoleNames.Owner).Value;
        var renterRole = Role.CreateSystem(RoleNames.Renter).Value;
        var actor = CreateUser(ownerRole.Id, TenantId.New());
        var target = CreateUser(renterRole.Id, TenantId.New());

        return (actor, target, [ownerRole, renterRole]);
    }

    private static (User Actor, User Target, IReadOnlyList<Role> Roles) CreateUsersInSameTenant(TenantId tenantId)
    {
        var ownerRole = Role.CreateSystem(RoleNames.Owner).Value;
        var renterRole = Role.CreateSystem(RoleNames.Renter).Value;
        var actor = CreateUser(ownerRole.Id, tenantId);
        var target = CreateUser(renterRole.Id, tenantId);

        return (actor, target, [ownerRole, renterRole]);
    }

    private static User CreateUser(RoleId roleId, TenantId? tenantId = null)
    {
        var created = User.Create(
            roleId,
            "Nguyen Van A",
            "a@b.com",
            "hash",
            "0901234567",
            "Ha Noi",
            Gender.Male,
            new DateTime(1990, 1, 1, 0, 0, 0, DateTimeKind.Utc));

        Assert.False(created.IsError);

        if (tenantId is { } id)
        {
            var bound = created.Value.BindTenant(id);
            Assert.False(bound.IsError);
        }

        return created.Value;
    }

    private sealed class FakePermissionReader : IUserPermissionReader
    {
        public int Calls { get; private set; }

        public Task<IReadOnlyList<UserPermissionStateResponse>?> GetStatesAsync(
            UserId userId, CancellationToken cancellationToken = default)
        {
            Calls++;
            IReadOnlyList<UserPermissionStateResponse> states =
            [
                new(Guid.NewGuid(), "user.read", "Xem người dùng", true, "Inherit", true)
            ];

            return Task.FromResult<IReadOnlyList<UserPermissionStateResponse>?>(states);
        }

        public Task<IReadOnlySet<string>> GetEffectivePermissionCodesAsync(
            UserId userId, CancellationToken cancellationToken = default) =>
            Task.FromResult<IReadOnlySet<string>>(new HashSet<string>(StringComparer.Ordinal));
    }

    private sealed class FakeUserRepository(IReadOnlyList<User> users) : IUserRepository
    {
        public Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default) =>
            Task.FromResult(users.FirstOrDefault(
                user => string.Equals(user.Email, email, StringComparison.Ordinal)));

        public Task<User?> GetByIdAsync(UserId id, CancellationToken cancellationToken = default) =>
            Task.FromResult(users.FirstOrDefault(user => user.Id == id));

        public Task<IReadOnlyList<User>> GetPageAsync(
            int page, int pageSize, string? search, CancellationToken cancellationToken = default) =>
            Task.FromResult<IReadOnlyList<User>>([]);

        public Task<int> CountAsync(string? search, CancellationToken cancellationToken = default) =>
            Task.FromResult(0);

        public Task<IReadOnlyList<User>> GetPageByTenantAsync(
            TenantId tenantId, int page, int pageSize, string? search,
            CancellationToken cancellationToken = default) =>
            Task.FromResult<IReadOnlyList<User>>([]);

        public Task<int> CountByTenantAsync(
            TenantId tenantId, string? search, CancellationToken cancellationToken = default) =>
            Task.FromResult(0);

        public Task<bool> ExistsRoleInUseAsync(RoleId roleId, CancellationToken cancellationToken = default) =>
            Task.FromResult(false);

        public Task AddAsync(User user, CancellationToken cancellationToken = default) =>
            Task.CompletedTask;

        public Task DeleteAsync(User user, CancellationToken cancellationToken = default) =>
            Task.CompletedTask;
    }

    private sealed class FakeRoleRepository(IReadOnlyList<Role> roles) : IRoleRepository
    {
        public Task<IReadOnlyList<Role>> GetAllAsync(CancellationToken cancellationToken = default) =>
            Task.FromResult(roles);

        public Task<IReadOnlyList<Role>> GetForTenantAsync(
            TenantId tenantId, CancellationToken cancellationToken = default) =>
            Task.FromResult<IReadOnlyList<Role>>(
                roles.Where(role => role.TenantId == tenantId).ToList());

        public Task<Role?> GetByIdAsync(RoleId id, CancellationToken cancellationToken = default) =>
            Task.FromResult(roles.FirstOrDefault(role => role.Id == id));

        public Task<Role?> GetByNameAsync(string name, CancellationToken cancellationToken = default) =>
            Task.FromResult(roles.FirstOrDefault(
                role => string.Equals(role.Name, name, StringComparison.Ordinal)));

        public Task<Role?> GetByNameForTenantAsync(
            string name, TenantId tenantId, CancellationToken cancellationToken = default) =>
            Task.FromResult(roles.FirstOrDefault(
                role => string.Equals(role.Name, name, StringComparison.Ordinal)
                    && role.TenantId == tenantId));

        public Task AddAsync(Role role, CancellationToken cancellationToken = default) =>
            Task.CompletedTask;

        public Task DeleteAsync(Role role, CancellationToken cancellationToken = default) =>
            Task.CompletedTask;
    }
}
