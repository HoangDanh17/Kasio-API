using System.Security.Cryptography;
using ErrorOr;
using Kasio.Application.Common.Interfaces;
using Kasio.Application.Leases;
using Kasio.Contracts.Lease;
using Kasio.Domain.Leases;
using Kasio.Domain.Repositories;
using Kasio.Domain.Roles;
using Kasio.Domain.Rooms;
using Kasio.Domain.Users;
using MediatR;

namespace Kasio.Application.Leases.Commands.ConfirmLease;

public sealed class ConfirmLeaseCommandHandler(
    ILeaseRepository leaseRepository,
    IUserRepository userRepository,
    IRoleRepository roleRepository,
    IRoomRepository roomRepository,
    ILeaseVersionRepository versionRepository,
    ILeaseRevisionRepository revisionRepository,
    ILeaseSignatureRepository signatureRepository,
    IPasswordHasher passwordHasher)
    : IRequestHandler<ConfirmLeaseCommand, ErrorOr<LeaseResponse>>
{
    public async Task<ErrorOr<LeaseResponse>> Handle(
        ConfirmLeaseCommand request, CancellationToken cancellationToken)
    {
        var leaseResult = await FindPendingLeaseAsync(request.Token, cancellationToken);

        if (leaseResult.IsError)
            return leaseResult.Errors;

        var lease = leaseResult.Value;
        var userResult = await ResolveRenterAsync(lease, cancellationToken);

        if (userResult.IsError)
            return userResult.Errors;

        var activated = await ActivateAsync(
            lease, userResult.Value, request.Ip, request.Device, cancellationToken);

        if (activated.IsError)
            return activated.Errors;

        return LeaseMapping.ToResponse(lease);
    }

    private async Task<ErrorOr<Lease>> FindPendingLeaseAsync(
        string token, CancellationToken cancellationToken)
    {
        var tokenHash = LeaseInvitationToken.HashToken(token);
        var lease = await leaseRepository.GetByInvitationHashAsync(tokenHash, cancellationToken);

        if (lease is null
            || lease.Status != LeaseStatus.PendingRenterSignature
            || lease.InvitationUsedAt is not null
            || lease.InvitationExpiresAt is not { } expiresAt
            || expiresAt <= DateTime.UtcNow)
            return LeaseErrors.InvitationExpired;

        return lease;
    }

    private async Task<ErrorOr<User>> ResolveRenterAsync(
        Lease lease, CancellationToken cancellationToken)
    {
        var user = await userRepository.GetByEmailAsync(lease.RenterEmail, cancellationToken);

        if (user is not null)
            return user.IsActive ? user : UserErrors.AccountDisabled;

        var renterRole = await roleRepository.GetByNameAsync(RoleNames.Renter, cancellationToken);

        if (renterRole is null)
            return RoleErrors.NotFound;

        // Khách thuê đăng nhập bằng OTP; mật khẩu chỉ là placeholder ngẫu nhiên.
        var randomPassword = Convert.ToBase64String(RandomNumberGenerator.GetBytes(32));

        var created = User.Create(
            renterRole.Id,
            lease.RenterFullName,
            lease.RenterEmail,
            passwordHasher.HashPassword(randomPassword),
            lease.RenterPhone,
            lease.RenterAddress,
            lease.RenterGender,
            lease.RenterDob);

        if (created.IsError)
            return created.Errors;

        var bound = created.Value.BindTenant(lease.TenantId);

        if (bound.IsError)
            return bound.Errors;

        await userRepository.AddAsync(created.Value, cancellationToken);

        return created.Value;
    }

    private async Task<ErrorOr<Success>> ActivateAsync(
        Lease lease, User user, string? ip, string? device, CancellationToken cancellationToken)
    {
        var room = await roomRepository.GetByIdForTenantAsync(
            lease.RoomId, lease.TenantId, cancellationToken);

        if (room is null)
            return RoomErrors.NotFound;

        if (room.Status is not (RoomStatus.Vacant or RoomStatus.Reserved))
            return LeaseErrors.RoomNotVacant;

        var latestVersion = await versionRepository.GetLatestForLeaseAsync(
            lease.Id, cancellationToken);

        if (latestVersion is null)
            return LeaseErrors.VersionNotFound;

        var activated = lease.Activate(user.Id);

        if (activated.IsError)
            return activated.Errors;

        var roomChanged = room.ChangeStatus(RoomStatus.Occupied);

        if (roomChanged.IsError)
            return roomChanged.Errors;

        var signature = LeaseSignature.Create(
            lease.TenantId,
            latestVersion.Id,
            user.Id,
            RoleNames.Renter,
            ip,
            device,
            latestVersion.ContentHash,
            "v1");

        var revision = LeaseRevision.Create(
            lease.TenantId,
            lease.Id,
            lease.CurrentRevisionNo,
            "Activated",
            latestVersion.ContentHash,
            latestVersion.ContentHash,
            latestVersion.Snapshot,
            user.Id,
            "Renter confirmed the lease");

        await signatureRepository.AddAsync(signature, cancellationToken);
        await revisionRepository.AddAsync(revision, cancellationToken);

        return Result.Success;
    }
}
