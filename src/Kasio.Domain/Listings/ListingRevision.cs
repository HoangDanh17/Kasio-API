using ErrorOr;
using Kasio.Domain.Common;
using Kasio.Domain.Users;

namespace Kasio.Domain.Listings;

/// <summary>Một phiên bản bất biến của nội dung tin đăng; chỉ revision đang chờ mới sửa được.</summary>
public sealed class ListingRevision : Entity<ListingRevisionId>
{
    public ListingId ListingId { get; private set; }
    public int RevisionNo { get; private set; }
    public string Title { get; private set; } = null!;
    public string Description { get; private set; } = null!;
    public long Rent { get; private set; }
    public long Deposit { get; private set; }
    public decimal Area { get; private set; }
    public bool AddressHidden { get; private set; }
    private List<string> _amenities = [];
    public IReadOnlyList<string> Amenities => _amenities;
    public ListingRevisionStatus Status { get; private set; } = ListingRevisionStatus.PendingReview;
    public string? RejectReason { get; private set; }
    public UserId? ReviewedByUserId { get; private set; }
    public DateTime? ReviewedAt { get; private set; }
    public DateTime CreatedAt { get; private set; }
    private List<ListingPhoto> _photos = [];
    public IReadOnlyList<ListingPhoto> Photos => _photos;

    private ListingRevision() { }

    internal static ErrorOr<ListingRevision> Create(
        ListingId listingId,
        int revisionNo,
        ListingContent content,
        IReadOnlyList<ListingPhotoInput> photos)
    {
        var validation = ValidateContent(content);

        if (validation.IsError)
            return validation.Errors;

        if (photos.Count is < 1 or > 20)
            return ListingErrors.InvalidPhotos;

        var revision = new ListingRevision
        {
            Id = ListingRevisionId.New(),
            ListingId = listingId,
            RevisionNo = revisionNo,
            Title = content.Title.Trim(),
            Description = content.Description.Trim(),
            Rent = content.Rent,
            Deposit = content.Deposit,
            Area = content.Area,
            AddressHidden = content.AddressHidden,
            _amenities = NormalizeAmenities(content.Amenities),
            Status = ListingRevisionStatus.PendingReview,
            CreatedAt = DateTime.UtcNow
        };

        var photosResult = BuildPhotos(revision.Id, photos);

        if (photosResult.IsError)
            return photosResult.Errors;

        revision._photos = photosResult.Value;
        return revision;
    }

    internal ErrorOr<Success> Update(
        ListingContent content,
        IReadOnlyList<ListingPhotoInput> photos)
    {
        if (Status == ListingRevisionStatus.Approved)
            return ListingErrors.InvalidStatusTransition;

        var validation = ValidateContent(content);

        if (validation.IsError)
            return validation.Errors;

        if (photos.Count is < 1 or > 20)
            return ListingErrors.InvalidPhotos;

        var photosResult = BuildPhotos(Id, photos);

        if (photosResult.IsError)
            return photosResult.Errors;

        Title = content.Title.Trim();
        Description = content.Description.Trim();
        Rent = content.Rent;
        Deposit = content.Deposit;
        Area = content.Area;
        AddressHidden = content.AddressHidden;
        _amenities = NormalizeAmenities(content.Amenities);
        _photos = photosResult.Value;
        Status = ListingRevisionStatus.PendingReview;
        RejectReason = null;
        ReviewedByUserId = null;
        ReviewedAt = null;

        return Result.Success;
    }

    internal ErrorOr<Success> Approve(UserId reviewerUserId)
    {
        if (Status != ListingRevisionStatus.PendingReview)
            return ListingErrors.InvalidStatusTransition;

        Status = ListingRevisionStatus.Approved;
        ReviewedByUserId = reviewerUserId;
        ReviewedAt = DateTime.UtcNow;

        return Result.Success;
    }

    internal ErrorOr<Success> Reject(UserId reviewerUserId, string reason)
    {
        if (Status != ListingRevisionStatus.PendingReview)
            return ListingErrors.InvalidStatusTransition;

        if (string.IsNullOrWhiteSpace(reason) || reason.Trim().Length > 1000)
            return ListingErrors.InvalidRejectReason;

        Status = ListingRevisionStatus.Rejected;
        RejectReason = reason.Trim();
        ReviewedByUserId = reviewerUserId;
        ReviewedAt = DateTime.UtcNow;

        return Result.Success;
    }

    private static ErrorOr<Success> ValidateContent(ListingContent content)
    {
        var title = content.Title?.Trim() ?? string.Empty;
        var description = content.Description?.Trim() ?? string.Empty;

        if (title.Length is < 10 or > 200)
            return ListingErrors.InvalidTitle;

        if (description.Length is < 10 or > 4000)
            return ListingErrors.InvalidDescription;

        if (content.Rent < 0 || content.Deposit < 0)
            return ListingErrors.InvalidMoney;

        if (content.Area <= 0)
            return ListingErrors.InvalidArea;

        if (content.Amenities.Count > 20
            || content.Amenities.Any(item => string.IsNullOrWhiteSpace(item) || item.Trim().Length > 50))
            return ListingErrors.InvalidAmenities;

        return Result.Success;
    }

    private static ErrorOr<List<ListingPhoto>> BuildPhotos(
        ListingRevisionId revisionId,
        IReadOnlyList<ListingPhotoInput> inputs)
    {
        var photos = new List<ListingPhoto>(inputs.Count);
        var coverAssigned = false;

        for (var index = 0; index < inputs.Count; index++)
        {
            var input = inputs[index];
            var isCover = input.IsCover && !coverAssigned;
            coverAssigned |= isCover;

            var created = ListingPhoto.Create(revisionId, input with { IsCover = isCover }, index);

            if (created.IsError)
                return created.Errors;

            photos.Add(created.Value);
        }

        if (!coverAssigned && photos.Count > 0)
            photos[0].SetCover(true);

        return photos;
    }

    private static List<string> NormalizeAmenities(IReadOnlyList<string> amenities) =>
        amenities
            .Where(item => !string.IsNullOrWhiteSpace(item))
            .Select(item => item.Trim())
            .Distinct(StringComparer.Ordinal)
            .ToList();
}
