using ErrorOr;
using Kasio.Application.Common.Messaging;
using Kasio.Contracts.Common;
using Kasio.Contracts.MeterReading;
using Kasio.Domain.MeterReadings;

namespace Kasio.Application.MeterReadings.Queries.GetMyMeterReadings;

public sealed record GetMyMeterReadingsQuery(
    Guid RenterUserId,
    MeterReadingStatus? Status,
    int? Year,
    int? Month,
    int Page,
    int PageSize) : IQuery<PagedResponse<MeterReadingResponse>>;
