using System.Text.Json;
using DotNetCore.CAP;
using Kasio.Application.Common.Interfaces;
using Kasio.Application.Common.ReadModels;
using Kasio.Domain.Invoices;
using Kasio.Domain.Invoices.Events;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Kasio.Infrastructure.Persistence.ReadModelSync;

/// <summary>CAP subscriber chiếu hóa đơn sang MongoDB; idempotent vì luôn đọc trạng thái hiện tại.</summary>
public sealed class InvoiceProjectionConsumer(
    KasioDbContext dbContext,
    IInvoiceReadModel readModel,
    ILogger<InvoiceProjectionConsumer> logger) : ICapSubscribe
{
    [CapSubscribe(InvoiceEventTypes.Created, Group = "kasio.projection")]
    public Task OnCreated(JsonElement content) => ProjectAsync(content);

    [CapSubscribe(InvoiceEventTypes.RenterConfirmed, Group = "kasio.projection")]
    public Task OnRenterConfirmed(JsonElement content) => ProjectAsync(content);

    [CapSubscribe(InvoiceEventTypes.RenterDisputed, Group = "kasio.projection")]
    public Task OnRenterDisputed(JsonElement content) => ProjectAsync(content);

    [CapSubscribe(InvoiceEventTypes.DisputeResponded, Group = "kasio.projection")]
    public Task OnDisputeResponded(JsonElement content) => ProjectAsync(content);

    [CapSubscribe(InvoiceEventTypes.DueDateExtended, Group = "kasio.projection")]
    public Task OnDueDateExtended(JsonElement content) => ProjectAsync(content);

    [CapSubscribe(InvoiceEventTypes.PaymentSubmitted, Group = "kasio.projection")]
    public Task OnPaymentSubmitted(JsonElement content) => ProjectAsync(content);

    [CapSubscribe(InvoiceEventTypes.PaymentConfirmed, Group = "kasio.projection")]
    public Task OnPaymentConfirmed(JsonElement content) => ProjectAsync(content);

    [CapSubscribe(InvoiceEventTypes.MarkedOverdue, Group = "kasio.projection")]
    public Task OnMarkedOverdue(JsonElement content) => ProjectAsync(content);

    [CapSubscribe(InvoiceEventTypes.Voided, Group = "kasio.projection")]
    public Task OnVoided(JsonElement content) => ProjectAsync(content);

    [CapSubscribe(InvoiceEventTypes.UnconfirmedIssued, Group = "kasio.projection")]
    public Task OnUnconfirmedIssued(JsonElement content) => ProjectAsync(content);

    private async Task ProjectAsync(JsonElement content)
    {
        var id = EventPayloadReader.ReadId(content, "Id");
        var occurredOn = EventPayloadReader.ReadDateTime(content, "OccurredOnUtc");

        if (id is null)
            return;

        for (var attempt = 0; attempt < 6; attempt++)
        {
            var invoice = await dbContext.Invoices
                .AsNoTracking()
                .FirstOrDefaultAsync(item => item.Id == new InvoiceId(id.Value))
                .ConfigureAwait(false);

            if (invoice is not null
                && (occurredOn is null
                    || invoice.UpdatedAt >= occurredOn.Value.AddMilliseconds(-1)))
            {
                var representative = await dbContext.Leases
                    .AsNoTracking()
                    .Where(lease => lease.Id == invoice.LeaseId)
                    .Select(lease => lease.RepresentativeUserId)
                    .FirstOrDefaultAsync()
                    .ConfigureAwait(false);

                await readModel.UpsertAsync(
                    InvoiceReadDocument.From(invoice, representative?.Value))
                    .ConfigureAwait(false);

                return;
            }

            // Event có thể tới trước khi transaction ghi DB commit; chờ một nhịp rồi đọc lại.
            await Task.Delay(200).ConfigureAwait(false);
        }

        logger.LogWarning(
            "Bỏ qua projection hóa đơn {InvoiceId}: chưa thấy trạng thái mới hơn event.",
            id.Value);
    }
}
