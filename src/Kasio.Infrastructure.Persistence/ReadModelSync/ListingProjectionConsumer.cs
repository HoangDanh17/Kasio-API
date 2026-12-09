using System.Text.Json;
using DotNetCore.CAP;
using Kasio.Application.Common.Interfaces;
using Kasio.Application.Common.ReadModels;
using Kasio.Domain.Listings;
using Kasio.Domain.Listings.Events;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Kasio.Infrastructure.Persistence.ReadModelSync;

/// <summary>CAP subscriber chiếu tin đăng đã publish sang MongoDB; bản pending không lên marketplace.</summary>
public sealed class ListingProjectionConsumer(
    KasioDbContext dbContext,
    IListingReadModel readModel,
    ILogger<ListingProjectionConsumer> logger) : ICapSubscribe
{
    [CapSubscribe(ListingEventTypes.Created, Group = "kasio.projection")]
    public Task OnCreated(JsonElement content) => ProjectAsync(content);

    [CapSubscribe(ListingEventTypes.Updated, Group = "kasio.projection")]
    public Task OnUpdated(JsonElement content) => ProjectAsync(content);

    [CapSubscribe(ListingEventTypes.Approved, Group = "kasio.projection")]
    public Task OnApproved(JsonElement content) => ProjectAsync(content);

    [CapSubscribe(ListingEventTypes.Rejected, Group = "kasio.projection")]
    public Task OnRejected(JsonElement content) => ProjectAsync(content);

    [CapSubscribe(ListingEventTypes.Closed, Group = "kasio.projection")]
    public Task OnClosed(JsonElement content) => ProjectAsync(content);

    private async Task ProjectAsync(JsonElement content)
    {
        var id = EventPayloadReader.ReadId(content, "Id");
        var occurredOn = EventPayloadReader.ReadDateTime(content, "OccurredOnUtc");

        if (id is null)
            return;

        for (var attempt = 0; attempt < 6; attempt++)
        {
            var listing = await dbContext.Listings
                .AsNoTracking()
                .Include(item => item.Revisions)
                .ThenInclude(revision => revision.Photos)
                .AsSplitQuery()
                .FirstOrDefaultAsync(item => item.Id == new ListingId(id.Value))
                .ConfigureAwait(false);

            if (listing is not null
                && (occurredOn is null
                    || listing.UpdatedAt >= occurredOn.Value.AddMilliseconds(-1)))
            {
                await ProjectListingAsync(listing).ConfigureAwait(false);
                return;
            }

            await Task.Delay(200).ConfigureAwait(false);
        }

        logger.LogWarning(
            "Bỏ qua projection tin đăng {ListingId}: chưa thấy trạng thái mới hơn event.",
            id.Value);
    }

    private async Task ProjectListingAsync(Listing listing)
    {
        if (listing.Status == ListingStatus.Closed || listing.CurrentRevision is null)
        {
            await readModel.DeleteAsync(listing.Id.Value).ConfigureAwait(false);
            return;
        }

        var room = await dbContext.Rooms
            .AsNoTracking()
            .FirstOrDefaultAsync(item => item.Id == listing.RoomId)
            .ConfigureAwait(false);

        var property = await dbContext.Properties
            .AsNoTracking()
            .FirstOrDefaultAsync(item => item.Id == listing.PropertyId)
            .ConfigureAwait(false);

        if (room is null || property is null)
        {
            await readModel.DeleteAsync(listing.Id.Value).ConfigureAwait(false);
            return;
        }

        await readModel.UpsertAsync(
            ListingReadDocument.From(listing, listing.CurrentRevision, property, room))
            .ConfigureAwait(false);
    }
}
