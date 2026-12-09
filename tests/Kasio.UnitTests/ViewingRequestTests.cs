using Kasio.Domain.Listings;
using Kasio.Domain.Tenants;
using Kasio.Domain.Users;
using Xunit;

namespace Kasio.UnitTests;

public sealed class ViewingRequestTests
{
    [Fact]
    public void Create_starts_as_new_and_normalizes_phone()
    {
        var request = CreateRequest();

        Assert.Equal(ViewingRequestStatus.New, request.Status);
        Assert.Equal("0901234567", request.SeekerPhone);
        Assert.Null(request.HandledByUserId);
    }

    [Fact]
    public void Valid_transitions_update_status_and_handler()
    {
        var request = CreateRequest();
        var actor = UserId.New();

        Assert.False(request.ChangeStatus(ViewingRequestStatus.Contacted, actor).IsError);
        Assert.False(request.ChangeStatus(ViewingRequestStatus.Scheduled, actor).IsError);
        Assert.False(request.ChangeStatus(ViewingRequestStatus.Completed, actor).IsError);
        Assert.False(request.ChangeStatus(ViewingRequestStatus.Closed, actor).IsError);

        Assert.Equal(ViewingRequestStatus.Closed, request.Status);
        Assert.Equal(actor, request.HandledByUserId);
    }

    [Fact]
    public void Invalid_transition_is_rejected()
    {
        var request = CreateRequest();

        var result = request.ChangeStatus(ViewingRequestStatus.Completed, UserId.New());

        Assert.True(result.IsError);
        Assert.Equal("ViewingRequest.InvalidStatusTransition", result.FirstError.Code);
    }

    [Fact]
    public void Desired_time_must_be_in_the_future()
    {
        var result = ViewingRequest.Create(
            TenantId.New(), ListingId.New(), "Nguyen Van A", "0901234567",
            null, DateTime.UtcNow.AddMinutes(-1));

        Assert.True(result.IsError);
        Assert.Equal("ViewingRequest.InvalidDesiredAt", result.FirstError.Code);
    }

    [Fact]
    public void Invalid_phone_is_rejected()
    {
        var result = ViewingRequest.Create(
            TenantId.New(), ListingId.New(), "Nguyen Van A", "abc", null, null);

        Assert.True(result.IsError);
        Assert.Equal("ViewingRequest.InvalidPhone", result.FirstError.Code);
    }

    private static ViewingRequest CreateRequest()
    {
        var result = ViewingRequest.Create(
            TenantId.New(),
            ListingId.New(),
            "Nguyen Van A",
            "0901234567",
            "Muốn xem phòng cuối tuần",
            DateTime.UtcNow.AddDays(2));

        Assert.False(result.IsError);
        return result.Value;
    }
}
