using ErrorOr;
using Kasio.Domain.Common;
using Kasio.Domain.Listings.Events;
using Kasio.Domain.Properties;
using Kasio.Domain.Rooms;
using Kasio.Domain.Tenants;
using Kasio.Domain.Users;

namespace Kasio.Domain.Listings;

/// <summary>
/// Tin đăng gắn với một phòng. Bản công khai là revision đã duyệt; sửa tin đã publish
/// tạo revision mới chờ duyệt, bản cũ vẫn hiển thị.
/// </summary>
public sealed class Listing : AggregateRoot<ListingId>
{
    public TenantId TenantId { get; private set; }
    public RoomId RoomId { get; private set; }
    public PropertyId PropertyId { get; private set; }
    public ListingStatus Status { get; private set; } = ListingStatus.PendingReview;
    public ListingRevisionId? CurrentRevisionId { get; private set; }
    public ListingRevisionId? PendingRevisionId { get; private set; }
    public UserId CreatedByUserId { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime UpdatedAt { get; private set; }
    public DateTime? ClosedAt { get; private set; }
    public int Version { get; private set; } = 1;
    private readonly List<ListingRevision> _revisions = [];
    public IReadOnlyList<ListingRevision> Revisions => _revisions;

    public ListingRevision? CurrentRevision =>
        CurrentRevisionId is { } id ? _revisions.FirstOrDefault(revision => revision.Id == id) : null;

    public ListingRevision? PendingRevision =>
        PendingRevisionId is { } id ? _revisions.FirstOrDefault(revision => revision.Id == id) : null;

    private Listing() { }

    public static ErrorOr<Listing> Create(
        TenantId tenantId,
        RoomId roomId,
        PropertyId propertyId,
        UserId createdByUserId,
        bool autoApprove,
        ListingContent content,
        IReadOnlyList<ListingPhotoInput> photos)
    {
        if (tenantId.Value == Guid.Empty)
            return ListingErrors.InvalidTenant;

        if (roomId.Value == Guid.Empty)
            return ListingErrors.InvalidRoom;

        if (propertyId.Value == Guid.Empty)
            return ListingErrors.InvalidProperty;

        if (createdByUserId.Value == Guid.Empty)
            return ListingErrors.InvalidTenant;

        var listingId = ListingId.New();
        var revisionResult = ListingRevision.Create(listingId, 1, content, photos);

        if (revisionResult.IsError)
            return revisionResult.Errors;

        var now = DateTime.UtcNow;
        var listing = new Listing
        {
            Id = listingId,
            TenantId = tenantId,
            RoomId = roomId,
            PropertyId = propertyId,
            CreatedByUserId = createdByUserId,
            CreatedAt = now,
            UpdatedAt = now,
            Version = 1
        };

        var revision = revisionResult.Value;
        listing._revisions.Add(revision);

        if (autoApprove)
        {
            var approved = revision.Approve(createdByUserId);

            if (approved.IsError)
                return approved.Errors;

            listing.Status = ListingStatus.Published;
            listing.CurrentRevisionId = revision.Id;
        }
        else
        {
            listing.Status = ListingStatus.PendingReview;
            listing.PendingRevisionId = revision.Id;
        }

        listing.RaiseDomainEvent(new ListingCreatedDomainEvent(
            listing.Id, tenantId, roomId, autoApprove, now));

        return listing;
    }

    public ErrorOr<Success> UpdateContent(
        ListingContent content,
        IReadOnlyList<ListingPhotoInput> photos)
    {
        if (Status == ListingStatus.Closed)
            return ListingErrors.Closed;

        if (PendingRevision is { } pending)
        {
            var updated = pending.Update(content, photos);

            if (updated.IsError)
                return updated.Errors;

            Touch();
            RaiseUpdated(pending.RevisionNo);
            return Result.Success;
        }

        if (CurrentRevision is { } current)
        {
            var nextRevisionNo = _revisions.Max(revision => revision.RevisionNo) + 1;
            var created = ListingRevision.Create(Id, nextRevisionNo, content, photos);

            if (created.IsError)
                return created.Errors;

            _revisions.Add(created.Value);
            PendingRevisionId = created.Value.Id;
            Touch();
            RaiseUpdated(nextRevisionNo);
            return Result.Success;
        }

        var latest = _revisions
            .OrderByDescending(revision => revision.RevisionNo)
            .FirstOrDefault();

        if (latest is null)
            return ListingErrors.InvalidStatusTransition;

        var edited = latest.Update(content, photos);

        if (edited.IsError)
            return edited.Errors;

        Status = ListingStatus.PendingReview;
        PendingRevisionId = latest.Id;
        Touch();
        RaiseUpdated(latest.RevisionNo);

        return Result.Success;
    }

    public ErrorOr<Success> Approve(UserId reviewerUserId)
    {
        if (Status == ListingStatus.Closed)
            return ListingErrors.Closed;

        var pending = PendingRevision;

        if (pending is null)
            return ListingErrors.NoPendingRevision;

        var approved = pending.Approve(reviewerUserId);

        if (approved.IsError)
            return approved.Errors;

        CurrentRevisionId = pending.Id;
        PendingRevisionId = null;
        Status = ListingStatus.Published;
        Touch();

        RaiseDomainEvent(new ListingApprovedDomainEvent(
            Id, TenantId, RoomId, pending.RevisionNo, UpdatedAt));

        return Result.Success;
    }

    public ErrorOr<Success> Reject(UserId reviewerUserId, string reason)
    {
        if (Status == ListingStatus.Closed)
            return ListingErrors.Closed;

        var pending = PendingRevision;

        if (pending is null)
            return ListingErrors.NoPendingRevision;

        var rejected = pending.Reject(reviewerUserId, reason);

        if (rejected.IsError)
            return rejected.Errors;

        if (CurrentRevisionId is null)
            Status = ListingStatus.Rejected;

        PendingRevisionId = null;
        Touch();

        RaiseDomainEvent(new ListingRejectedDomainEvent(
            Id, TenantId, RoomId, pending.RevisionNo, pending.RejectReason ?? string.Empty, UpdatedAt));

        return Result.Success;
    }

    public ErrorOr<Success> Close()
    {
        if (Status == ListingStatus.Closed)
            return Result.Success;

        Status = ListingStatus.Closed;
        ClosedAt = DateTime.UtcNow;
        Touch();

        RaiseDomainEvent(new ListingClosedDomainEvent(Id, TenantId, RoomId, UpdatedAt));

        return Result.Success;
    }

    public ErrorOr<Success> CancelPendingRevision()
    {
        var pending = PendingRevision;

        if (pending is null)
            return ListingErrors.NoPendingRevision;

        if (CurrentRevisionId is null)
            return ListingErrors.InvalidStatusTransition;

        _revisions.Remove(pending);
        PendingRevisionId = null;
        Touch();
        RaiseUpdated(pending.RevisionNo);

        return Result.Success;
    }

    private void RaiseUpdated(int revisionNo) =>
        RaiseDomainEvent(new ListingUpdatedDomainEvent(Id, TenantId, RoomId, revisionNo, UpdatedAt));

    private void Touch()
    {
        Version++;
        UpdatedAt = DateTime.UtcNow;
    }
}
