using Kasio.Contracts.Listing;
using Kasio.Domain.Listings;

namespace Kasio.Application.Listings;

internal static class ListingMapping
{
    public static ListingResponse ToResponse(Listing listing) => new(
        listing.Id.Value,
        listing.TenantId.Value,
        listing.RoomId.Value,
        listing.PropertyId.Value,
        listing.Status.ToString(),
        listing.CurrentRevision is { } current ? ToRevision(current) : null,
        listing.PendingRevision is { } pending ? ToRevision(pending) : null,
        listing.CreatedAt,
        listing.UpdatedAt,
        listing.ClosedAt);

    public static ListingRevisionResponse ToRevision(ListingRevision revision) => new(
        revision.Id.Value,
        revision.RevisionNo,
        revision.Title,
        revision.Description,
        revision.Rent,
        revision.Deposit,
        revision.Area,
        revision.AddressHidden,
        revision.Amenities.ToList(),
        revision.Photos
            .OrderBy(photo => photo.SortOrder)
            .Select(photo => new ListingPhotoResponse(
                photo.Id.Value, photo.Url, photo.IsCover, photo.SortOrder))
            .ToList(),
        revision.Status.ToString(),
        revision.RejectReason,
        revision.CreatedAt);

    public static ViewingRequestResponse ToResponse(ViewingRequest request, string listingTitle) => new(
        request.Id.Value,
        request.ListingId.Value,
        listingTitle,
        request.SeekerName,
        request.SeekerPhone,
        request.Message,
        request.DesiredAt,
        request.Status.ToString(),
        request.CreatedAt,
        request.UpdatedAt);
}
