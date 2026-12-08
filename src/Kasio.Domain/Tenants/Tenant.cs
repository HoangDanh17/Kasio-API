using ErrorOr;
using Kasio.Domain.Common;
using Kasio.Domain.Tenants.Events;
using Kasio.Domain.Users;

namespace Kasio.Domain.Tenants;

/// <summary>
/// Tenant là gốc sở hữu dữ liệu: Property/Room/Lease... đều treo vào Tenant.
/// Owner được gắn sau khi tenant đã tồn tại (admin tạo hộ), nên OwnerUserId nullable.
/// </summary>
public sealed class Tenant : AggregateRoot<TenantId>
{
    public string Name { get; private set; } = null!;
    public UserId? OwnerUserId { get; private set; }
    public TenantStatus Status { get; private set; } = TenantStatus.Active;
    public string? StatusReason { get; private set; }
    public bool AutoApprove { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime UpdatedAt { get; private set; }

    private Tenant() { }

    private Tenant(TenantId id, string name, DateTime createdAt)
    {
        Id = id;
        Name = name;
        Status = TenantStatus.Active;
        AutoApprove = false;
        CreatedAt = createdAt;
        UpdatedAt = createdAt;
    }

    public static ErrorOr<Tenant> Create(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            return TenantErrors.InvalidName;

        var now = DateTime.UtcNow;
        var tenant = new Tenant(TenantId.New(), name.Trim(), now);

        tenant.RaiseDomainEvent(new TenantCreatedDomainEvent(
            tenant.Id, tenant.Name, tenant.CreatedAt, DateTime.UtcNow));

        return tenant;
    }

    /// <summary>Gắn owner duy nhất cho tenant. Gọi lại với đúng owner đó là idempotent.</summary>
    public ErrorOr<Success> AttachOwner(UserId ownerUserId)
    {
        if (ownerUserId.Value == Guid.Empty)
            return TenantErrors.InvalidOwner;

        if (OwnerUserId == ownerUserId)
            return Result.Success;

        if (OwnerUserId is not null)
            return TenantErrors.AlreadyHasOwner;

        OwnerUserId = ownerUserId;
        Touch();
        RaiseDomainEvent(new TenantOwnerAssignedDomainEvent(Id, ownerUserId, UpdatedAt));

        return Result.Success;
    }

    public ErrorOr<Success> Suspend(string reason)
    {
        if (string.IsNullOrWhiteSpace(reason))
            return TenantErrors.StatusReasonRequired;

        var normalizedReason = reason.Trim();

        if (Status == TenantStatus.Suspended
            && string.Equals(StatusReason, normalizedReason, StringComparison.Ordinal))
            return Result.Success;

        Status = TenantStatus.Suspended;
        StatusReason = normalizedReason;
        Touch();

        RaiseDomainEvent(new TenantStatusChangedDomainEvent(
            Id, Status.ToString(), StatusReason, UpdatedAt));

        return Result.Success;
    }

    public ErrorOr<Success> Activate()
    {
        if (Status == TenantStatus.Active)
            return Result.Success;

        Status = TenantStatus.Active;
        StatusReason = null;
        Touch();

        RaiseDomainEvent(new TenantStatusChangedDomainEvent(
            Id, Status.ToString(), StatusReason, UpdatedAt));

        return Result.Success;
    }

    public ErrorOr<Success> SetAutoApprove(bool autoApprove)
    {
        if (AutoApprove == autoApprove)
            return Result.Success;

        AutoApprove = autoApprove;
        Touch();

        RaiseDomainEvent(new TenantAutoApproveChangedDomainEvent(Id, AutoApprove, UpdatedAt));

        return Result.Success;
    }

    private void Touch() => UpdatedAt = DateTime.UtcNow;
}
