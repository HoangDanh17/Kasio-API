using ErrorOr;
using Kasio.Application.Auths.Commands.Login;
using Kasio.Application.Common.Interfaces;
using Kasio.Domain.Repositories;
using Kasio.Domain.Roles;
using Kasio.Domain.Tenants;
using Kasio.Domain.Users;
using Xunit;

namespace Kasio.UnitTests;

public sealed class LoginCommandHandlerTests
{
    [Fact]
    public async Task Handle_returns_rate_limited_before_touching_password()
    {
        var attempts = new FakeLoginAttemptStore { RateLimited = true };
        var handler = CreateHandler(user: null, passwordValid: true, attempts: attempts);

        var result = await handler.Handle(new LoginCommand("a@b.com", "secret"), CancellationToken.None);

        Assert.True(result.IsError);
        Assert.Equal("User.LoginRateLimited", result.FirstError.Code);
        Assert.Equal(0, attempts.Failures);
        Assert.Equal(0, attempts.Resets);
    }

    [Fact]
    public async Task Handle_returns_too_many_attempts_without_touching_password_when_locked()
    {
        var attempts = new FakeLoginAttemptStore { Locked = true };
        var handler = CreateHandler(user: null, passwordValid: true, attempts: attempts);

        var result = await handler.Handle(new LoginCommand("a@b.com", "secret"), CancellationToken.None);

        Assert.True(result.IsError);
        Assert.Equal("User.TooManyLoginAttempts", result.FirstError.Code);
        Assert.Equal(0, attempts.Failures);
        Assert.Equal(0, attempts.Resets);
    }

    [Fact]
    public async Task Handle_registers_failure_for_wrong_password()
    {
        var attempts = new FakeLoginAttemptStore();
        var handler = CreateHandler(CreateUser(), passwordValid: false, attempts: attempts);

        var result = await handler.Handle(new LoginCommand("a@b.com", "wrong"), CancellationToken.None);

        Assert.True(result.IsError);
        Assert.Equal("User.InvalidCredentials", result.FirstError.Code);
        Assert.Equal(1, attempts.Failures);
        Assert.Equal(0, attempts.Resets);
    }

    [Fact]
    public async Task Handle_uses_invalid_credentials_for_inactive_account()
    {
        var attempts = new FakeLoginAttemptStore();
        var tokens = new FakeRefreshTokenStore();
        var handler = CreateHandler(CreateUser(active: false), passwordValid: true, attempts: attempts, tokens: tokens);

        var result = await handler.Handle(new LoginCommand("a@b.com", "secret"), CancellationToken.None);

        Assert.True(result.IsError);
        Assert.Equal("User.InvalidCredentials", result.FirstError.Code);
        Assert.Equal(0, tokens.Issued);
        Assert.Equal(0, attempts.Resets);
    }

    [Fact]
    public async Task Handle_resets_failures_and_issues_tokens_on_success()
    {
        var attempts = new FakeLoginAttemptStore();
        var tokens = new FakeRefreshTokenStore();
        var handler = CreateHandler(CreateUser(), passwordValid: true, attempts: attempts, tokens: tokens);

        var result = await handler.Handle(new LoginCommand("a@b.com", "secret"), CancellationToken.None);

        Assert.False(result.IsError);
        Assert.Equal("access-token", result.Value.AccessToken);
        Assert.Equal("refresh-token", result.Value.RefreshToken);
        Assert.Equal(1, attempts.Resets);
        Assert.Equal(1, tokens.Issued);
    }

    private static LoginCommandHandler CreateHandler(
        User? user,
        bool passwordValid,
        FakeLoginAttemptStore attempts,
        FakeRefreshTokenStore? tokens = null) =>
        new(
            new FakeUserRepository(user),
            new FakePasswordHasher(passwordValid),
            new FakeJwtTokenGenerator(),
            tokens ?? new FakeRefreshTokenStore(),
            attempts);

    private static User CreateUser(bool active = true)
    {
        var created = User.Create(
            new RoleId(Guid.NewGuid()),
            "Nguyen Van A",
            "a@b.com",
            "hash",
            "0901234567",
            "Ha Noi",
            Gender.Male,
            new DateTime(1990, 1, 1, 0, 0, 0, DateTimeKind.Utc));

        Assert.False(created.IsError);

        var user = created.Value;
        if (!active)
            user.Deactivate();

        return user;
    }

    private sealed class FakeLoginAttemptStore : ILoginAttemptStore
    {
        public bool RateLimited { get; init; }
        public bool Locked { get; init; }
        public int Failures { get; private set; }
        public int Resets { get; private set; }

        public Task<bool> IsRateLimitedAsync(string username, CancellationToken ct = default) =>
            Task.FromResult(RateLimited);

        public Task<bool> IsLockedAsync(string username, CancellationToken ct = default) =>
            Task.FromResult(Locked);

        public Task RegisterFailureAsync(string username, CancellationToken ct = default)
        {
            Failures++;
            return Task.CompletedTask;
        }

        public Task ResetAsync(string username, CancellationToken ct = default)
        {
            Resets++;
            return Task.CompletedTask;
        }
    }

    private sealed class FakeUserRepository(User? user) : IUserRepository
    {
        public Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default) =>
            Task.FromResult(user);

        public Task<User?> GetByIdAsync(UserId id, CancellationToken cancellationToken = default) =>
            Task.FromResult(user);

        public Task<IReadOnlyList<User>> GetPageAsync(
            int page,
            int pageSize,
            string? search,
            CancellationToken cancellationToken = default) =>
            Task.FromResult<IReadOnlyList<User>>([]);

        public Task<int> CountAsync(string? search, CancellationToken cancellationToken = default) =>
            Task.FromResult(0);

        public Task<IReadOnlyList<User>> GetPageByTenantAsync(
            TenantId tenantId,
            int page,
            int pageSize,
            string? search,
            CancellationToken cancellationToken = default) =>
            Task.FromResult<IReadOnlyList<User>>([]);

        public Task<int> CountByTenantAsync(
            TenantId tenantId, string? search, CancellationToken cancellationToken = default) =>
            Task.FromResult(0);

        public Task<bool> ExistsRoleInUseAsync(RoleId roleId, CancellationToken cancellationToken = default) =>
            Task.FromResult(false);

        public Task AddAsync(User userToAdd, CancellationToken cancellationToken = default) =>
            Task.CompletedTask;

        public Task DeleteAsync(User userToDelete, CancellationToken cancellationToken = default) =>
            Task.CompletedTask;
    }

    private sealed class FakePasswordHasher(bool valid) : IPasswordHasher
    {
        public string HashPassword(string password) => "hash";

        public bool VerifyPassword(string password, string passwordHash) => valid;
    }

    private sealed class FakeJwtTokenGenerator : IJwtTokenGenerator
    {
        public AccessToken Generate(User user) =>
            new("access-token", DateTime.UtcNow.AddHours(1));
    }

    private sealed class FakeRefreshTokenStore : IRefreshTokenStore
    {
        public int Issued { get; private set; }

        public Task<ErrorOr<string>> IssueAsync(UserId userId, CancellationToken cancellationToken = default)
        {
            Issued++;
            return Task.FromResult<ErrorOr<string>>("refresh-token");
        }

        public Task<ErrorOr<string>> IssueAsync(
            RefreshTokenTicket ticket,
            CancellationToken cancellationToken = default) =>
            throw new NotSupportedException();

        public Task<ErrorOr<RefreshTokenTicket>> ConsumeAsync(
            string token,
            CancellationToken cancellationToken = default) =>
            throw new NotSupportedException();

        public Task<ErrorOr<Success>> RevokeAsync(string token, CancellationToken cancellationToken = default) =>
            throw new NotSupportedException();

        public Task<ErrorOr<Success>> RevokeAllAsync(UserId userId, CancellationToken cancellationToken = default) =>
            throw new NotSupportedException();
    }
}
