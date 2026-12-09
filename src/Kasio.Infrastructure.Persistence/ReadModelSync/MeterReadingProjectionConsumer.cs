using System.Text.Json;
using DotNetCore.CAP;
using Kasio.Application.Common.Interfaces;
using Kasio.Application.Common.ReadModels;
using Kasio.Domain.MeterReadings;
using Kasio.Domain.MeterReadings.Events;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Kasio.Infrastructure.Persistence.ReadModelSync;

/// <summary>CAP subscriber chiếu chỉ số điện/nước sang MongoDB; idempotent theo trạng thái hiện tại.</summary>
public sealed class MeterReadingProjectionConsumer(
    KasioDbContext dbContext,
    IMeterReadingReadModel readModel,
    ILogger<MeterReadingProjectionConsumer> logger) : ICapSubscribe
{
    [CapSubscribe(MeterReadingEventTypes.Created, Group = "kasio.projection")]
    public Task OnCreated(JsonElement content) => ProjectAsync(content);

    [CapSubscribe(MeterReadingEventTypes.Updated, Group = "kasio.projection")]
    public Task OnUpdated(JsonElement content) => ProjectAsync(content);

    [CapSubscribe(MeterReadingEventTypes.Submitted, Group = "kasio.projection")]
    public Task OnSubmitted(JsonElement content) => ProjectAsync(content);

    [CapSubscribe(MeterReadingEventTypes.Confirmed, Group = "kasio.projection")]
    public Task OnConfirmed(JsonElement content) => ProjectAsync(content);

    [CapSubscribe(MeterReadingEventTypes.Disputed, Group = "kasio.projection")]
    public Task OnDisputed(JsonElement content) => ProjectAsync(content);

    [CapSubscribe(MeterReadingEventTypes.DisputeResponded, Group = "kasio.projection")]
    public Task OnDisputeResponded(JsonElement content) => ProjectAsync(content);

    private async Task ProjectAsync(JsonElement content)
    {
        var id = EventPayloadReader.ReadId(content, "Id");
        var occurredOn = EventPayloadReader.ReadDateTime(content, "OccurredOnUtc");

        if (id is null)
            return;

        for (var attempt = 0; attempt < 6; attempt++)
        {
            var reading = await dbContext.MeterReadings
                .AsNoTracking()
                .FirstOrDefaultAsync(item => item.Id == new MeterReadingId(id.Value))
                .ConfigureAwait(false);

            if (reading is not null
                && (occurredOn is null
                    || reading.UpdatedAt >= occurredOn.Value.AddMilliseconds(-1)))
            {
                var representative = await dbContext.Leases
                    .AsNoTracking()
                    .Where(lease => lease.Id == reading.LeaseId)
                    .Select(lease => lease.RepresentativeUserId)
                    .FirstOrDefaultAsync()
                    .ConfigureAwait(false);

                await readModel.UpsertAsync(
                    MeterReadingReadDocument.From(reading, representative?.Value))
                    .ConfigureAwait(false);

                return;
            }

            await Task.Delay(200).ConfigureAwait(false);
        }

        logger.LogWarning(
            "Bỏ qua projection chỉ số {MeterReadingId}: chưa thấy trạng thái mới hơn event.",
            id.Value);
    }
}
