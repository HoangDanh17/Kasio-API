using Kasio.Application.Common.ReadModels;
using Kasio.Contracts.Listing;
using Kasio.Infrastructure.Persistence.ReadModel.Documents;

namespace Kasio.Infrastructure.Persistence.ReadModel.Mapping;

internal static class ListingDocumentMapping
{
    public static ListingMongoDocument ToDocument(ListingReadDocument source) => new()
    {
        Id = source.Id,
        TenantId = source.TenantId,
        RoomId = source.RoomId,
        RoomCode = source.RoomCode,
        PropertyId = source.PropertyId,
        PropertyName = source.PropertyName,
        Address = source.Address,
        Province = source.Province,
        Ward = source.Ward,
        Title = source.Title,
        Description = source.Description,
        Rent = source.Rent,
        Deposit = source.Deposit,
        Area = source.Area,
        AddressHidden = source.AddressHidden,
        Amenities = source.Amenities.ToArray(),
        Photos = source.Photos.ToArray(),
        CoverPhotoUrl = source.CoverPhotoUrl,
        RevisionNo = source.RevisionNo,
        PublishedAt = source.PublishedAt,
    };

    public static MarketplaceListingSummaryResponse ToSummary(ListingMongoDocument source) => new(
        source.Id,
        source.RoomId,
        source.Title,
        source.Rent,
        source.Deposit,
        source.Area,
        source.PropertyName,
        source.Province,
        source.Ward,
        source.AddressHidden ? null : source.Address,
        source.CoverPhotoUrl,
        source.Amenities.ToList(),
        source.PublishedAt);

    public static MarketplaceListingDetailResponse ToDetail(ListingMongoDocument source) => new(
        source.Id,
        source.RoomId,
        source.Title,
        source.Description,
        source.Rent,
        source.Deposit,
        source.Area,
        source.PropertyName,
        source.Province,
        source.Ward,
        source.AddressHidden ? null : source.Address,
        source.AddressHidden,
        source.Amenities.ToList(),
        source.Photos.ToList(),
        source.PublishedAt);
}
