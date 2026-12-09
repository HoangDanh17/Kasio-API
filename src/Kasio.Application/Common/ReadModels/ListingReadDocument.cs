using Kasio.Contracts.Listing;
using Kasio.Domain.Listings;
using Kasio.Domain.Properties;
using Kasio.Domain.Rooms;

namespace Kasio.Application.Common.ReadModels;

/// <summary>Bản chiếu tin đăng đã publish sang MongoDB cho marketplace.</summary>
public sealed record ListingReadDocument(
    Guid Id,
    Guid TenantId,
    Guid RoomId,
    string RoomCode,
    Guid PropertyId,
    string PropertyName,
    string Address,
    string Province,
    string Ward,
    string Title,
    string Description,
    long Rent,
    long Deposit,
    decimal Area,
    bool AddressHidden,
    IReadOnlyList<string> Amenities,
    IReadOnlyList<string> Photos,
    string? CoverPhotoUrl,
    int RevisionNo,
    DateTime PublishedAt)
{
    public static ListingReadDocument From(
        Listing listing,
        ListingRevision revision,
        Property property,
        Room room) => new(
        listing.Id.Value,
        listing.TenantId.Value,
        room.Id.Value,
        room.Code,
        property.Id.Value,
        property.Name,
        property.Address,
        property.Province,
        property.Ward,
        revision.Title,
        revision.Description,
        revision.Rent,
        revision.Deposit,
        revision.Area,
        revision.AddressHidden,
        revision.Amenities.ToList(),
        revision.Photos
            .OrderBy(photo => photo.SortOrder)
            .Select(photo => photo.Url)
            .ToList(),
        revision.Photos
            .OrderBy(photo => photo.SortOrder)
            .FirstOrDefault(photo => photo.IsCover)?.Url
            ?? revision.Photos.OrderBy(photo => photo.SortOrder).FirstOrDefault()?.Url,
        revision.RevisionNo,
        revision.CreatedAt);
}
