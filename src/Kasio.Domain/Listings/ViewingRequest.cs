using ErrorOr;
using Kasio.Domain.Common;
using Kasio.Domain.Listings.Events;
using Kasio.Domain.Tenants;
using Kasio.Domain.Users;

namespace Kasio.Domain.Listings;

/// <summary>Yêu cầu xem phòng của Seeker; Owner xử lý theo trạng thái.</summary>
public sealed class ViewingRequest : AggregateRoot<ViewingRequestId>
{
    public TenantId TenantId { get; private set; }
    public ListingId ListingId { get; private set; }
    public string SeekerName { get; private set; } = null!;
    public string SeekerPhone { get; private set; } = null!;
    public string? Message { get; private set; }
    public DateTime? DesiredAt { get; private set; }
    public ViewingRequestStatus Status { get; private set; } = ViewingRequestStatus.New;
    public UserId? HandledByUserId { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime UpdatedAt { get; private set; }

    private ViewingRequest() { }

    public static ErrorOr<ViewingRequest> Create(
        TenantId tenantId,
        ListingId listingId,
        string seekerName,
        string seekerPhone,
        string? message,
        DateTime? desiredAt)
    {
        if (tenantId.Value == Guid.Empty)
            return ViewingRequestErrors.InvalidTenant;

        if (listingId.Value == Guid.Empty)
            return ViewingRequestErrors.InvalidListing;

        var name = seekerName?.Trim() ?? string.Empty;

        if (name.Length is < 2 or > 200)
            return ViewingRequestErrors.InvalidName;

        var phone = seekerPhone?.Trim() ?? string.Empty;

        if (phone.Length is < 10 or > 12 || !phone.All(char.IsDigit))
            return ViewingRequestErrors.InvalidPhone;

        if (message?.Length > 1000)
            return ViewingRequestErrors.InvalidMessage;

        if (desiredAt is { } value && value <= DateTime.UtcNow)
            return ViewingRequestErrors.InvalidDesiredAt;

        var now = DateTime.UtcNow;
        var request = new ViewingRequest
        {
            Id = ViewingRequestId.New(),
            TenantId = tenantId,
            ListingId = listingId,
            SeekerName = name,
            SeekerPhone = phone,
            Message = string.IsNullOrWhiteSpace(message) ? null : message.Trim(),
            DesiredAt = desiredAt,
            Status = ViewingRequestStatus.New,
            CreatedAt = now,
            UpdatedAt = now
        };

        request.RaiseDomainEvent(new ViewingRequestCreatedDomainEvent(
            request.Id, tenantId, listingId, now));

        return request;
    }

    public ErrorOr<Success> ChangeStatus(ViewingRequestStatus status, UserId actorUserId)
    {
        if (status == Status)
            return Result.Success;

        var allowed = (Status, status) switch
        {
            (ViewingRequestStatus.New, ViewingRequestStatus.Contacted) => true,
            (ViewingRequestStatus.New, ViewingRequestStatus.Scheduled) => true,
            (ViewingRequestStatus.New, ViewingRequestStatus.Closed) => true,
            (ViewingRequestStatus.New, ViewingRequestStatus.Cancelled) => true,
            (ViewingRequestStatus.Contacted, ViewingRequestStatus.Scheduled) => true,
            (ViewingRequestStatus.Contacted, ViewingRequestStatus.Completed) => true,
            (ViewingRequestStatus.Contacted, ViewingRequestStatus.Closed) => true,
            (ViewingRequestStatus.Contacted, ViewingRequestStatus.Cancelled) => true,
            (ViewingRequestStatus.Scheduled, ViewingRequestStatus.Completed) => true,
            (ViewingRequestStatus.Scheduled, ViewingRequestStatus.Closed) => true,
            (ViewingRequestStatus.Scheduled, ViewingRequestStatus.Cancelled) => true,
            (ViewingRequestStatus.Completed, ViewingRequestStatus.Closed) => true,
            _ => false
        };

        if (!allowed)
            return ViewingRequestErrors.InvalidStatusTransition;

        Status = status;
        HandledByUserId = actorUserId;
        UpdatedAt = DateTime.UtcNow;

        RaiseDomainEvent(new ViewingRequestStatusChangedDomainEvent(
            Id, TenantId, ListingId, status.ToString(), UpdatedAt));

        return Result.Success;
    }
}
