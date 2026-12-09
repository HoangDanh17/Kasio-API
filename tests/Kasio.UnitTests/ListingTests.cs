using Kasio.Domain.Listings;
using Kasio.Domain.Properties;
using Kasio.Domain.Rooms;
using Kasio.Domain.Tenants;
using Kasio.Domain.Users;
using Xunit;

namespace Kasio.UnitTests;

public sealed class ListingTests
{
    [Fact]
    public void Create_with_moderation_starts_pending()
    {
        var listing = CreateListing(autoApprove: false);

        Assert.Equal(ListingStatus.PendingReview, listing.Status);
        Assert.Null(listing.CurrentRevision);
        Assert.NotNull(listing.PendingRevision);
        Assert.Single(listing.Revisions);
        Assert.Contains(listing.DomainEvents, domainEvent => domainEvent is not null);
    }

    [Fact]
    public void Create_with_auto_approve_publishes_immediately()
    {
        var listing = CreateListing(autoApprove: true);

        Assert.Equal(ListingStatus.Published, listing.Status);
        Assert.NotNull(listing.CurrentRevision);
        Assert.Null(listing.PendingRevision);
    }

    [Fact]
    public void Approve_publishes_pending_revision()
    {
        var listing = CreateListing(autoApprove: false);

        var approved = listing.Approve(UserId.New());

        Assert.False(approved.IsError);
        Assert.Equal(ListingStatus.Published, listing.Status);
        Assert.NotNull(listing.CurrentRevision);
        Assert.Null(listing.PendingRevision);
    }

    [Fact]
    public void Editing_published_listing_creates_pending_revision_and_keeps_public_content()
    {
        var listing = CreateListing(autoApprove: true);
        var currentNo = listing.CurrentRevision!.RevisionNo;

        var updated = listing.UpdateContent(Content("Tiêu đề mới cho tin đăng"), Photos());

        Assert.False(updated.IsError);
        Assert.Equal(2, listing.PendingRevision!.RevisionNo);
        Assert.Equal(currentNo, listing.CurrentRevision!.RevisionNo);
        Assert.Equal(ListingStatus.Published, listing.Status);
    }

    [Fact]
    public void Rejecting_pending_revision_keeps_published_version()
    {
        var listing = CreateListing(autoApprove: true);
        listing.UpdateContent(Content("Tiêu đề mới cho tin đăng"), Photos());

        var rejected = listing.Reject(UserId.New(), "Ảnh chưa rõ");

        Assert.False(rejected.IsError);
        Assert.Equal(ListingStatus.Published, listing.Status);
        Assert.NotNull(listing.CurrentRevision);
        Assert.Null(listing.PendingRevision);
    }

    [Fact]
    public void Rejecting_initial_revision_marks_listing_rejected()
    {
        var listing = CreateListing(autoApprove: false);

        var rejected = listing.Reject(UserId.New(), "Thiếu thông tin");

        Assert.False(rejected.IsError);
        Assert.Equal(ListingStatus.Rejected, listing.Status);
        Assert.Null(listing.CurrentRevision);
    }

    [Fact]
    public void Close_is_idempotent_and_blocks_editing()
    {
        var listing = CreateListing(autoApprove: true);

        Assert.False(listing.Close().IsError);
        Assert.False(listing.Close().IsError);
        Assert.Equal(ListingStatus.Closed, listing.Status);

        var updated = listing.UpdateContent(Content("Tiêu đề mới cho tin đăng"), Photos());
        Assert.True(updated.IsError);
        Assert.Equal("Listing.Closed", updated.FirstError.Code);
    }

    [Fact]
    public void Photos_are_required_and_cover_is_normalized()
    {
        var result = Listing.Create(
            TenantId.New(), RoomId.New(), PropertyId.New(), UserId.New(), false,
            Content("Tiêu đề hợp lệ cho tin"), []);

        Assert.True(result.IsError);
        Assert.Equal("Listing.InvalidPhotos", result.FirstError.Code);

        var listing = CreateListing(autoApprove: true);
        Assert.Equal(2, listing.CurrentRevision!.Photos.Count);
        Assert.True(listing.CurrentRevision.Photos[0].IsCover);
    }

    private static Listing CreateListing(bool autoApprove)
    {
        var result = Listing.Create(
            TenantId.New(),
            RoomId.New(),
            PropertyId.New(),
            UserId.New(),
            autoApprove,
            Content("Phòng trọ sạch sẽ gần trung tâm"),
            Photos());

        Assert.False(result.IsError);
        return result.Value;
    }

    private static ListingContent Content(string title) => new(
        title,
        "Phòng có cửa sổ, nhà vệ sinh riêng, gần chợ và trường học.",
        3_000_000,
        3_000_000,
        25,
        false,
        ["Wifi", "Máy lạnh"]);

    private static List<ListingPhotoInput> Photos() =>
    [
        new("https://files.local/cover.jpg", true),
        new("https://files.local/room.jpg", false),
    ];
}
