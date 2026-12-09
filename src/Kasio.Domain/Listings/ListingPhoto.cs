using ErrorOr;
using Kasio.Domain.Common;

namespace Kasio.Domain.Listings;

public sealed class ListingPhoto : Entity<ListingPhotoId>
{
    public ListingRevisionId RevisionId { get; private set; }
    public string Url { get; private set; } = null!;
    public bool IsCover { get; private set; }
    public int SortOrder { get; private set; }

    private ListingPhoto() { }

    private ListingPhoto(
        ListingPhotoId id,
        ListingRevisionId revisionId,
        string url,
        bool isCover,
        int sortOrder)
    {
        Id = id;
        RevisionId = revisionId;
        Url = url;
        IsCover = isCover;
        SortOrder = sortOrder;
    }

    internal static ErrorOr<ListingPhoto> Create(
        ListingRevisionId revisionId,
        ListingPhotoInput input,
        int sortOrder)
    {
        if (string.IsNullOrWhiteSpace(input.Url) || input.Url.Trim().Length > 500)
            return ListingErrors.InvalidPhotos;

        return new ListingPhoto(
            ListingPhotoId.New(),
            revisionId,
            input.Url.Trim(),
            input.IsCover,
            sortOrder);
    }

    internal void SetCover(bool isCover) => IsCover = isCover;

    internal void SetSortOrder(int sortOrder) => SortOrder = sortOrder;
}
