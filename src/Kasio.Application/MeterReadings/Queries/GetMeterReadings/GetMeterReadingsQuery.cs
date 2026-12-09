using ErrorOr;
using Kasio.Application.Common.Messaging;
using Kasio.Contracts.Common;
using Kasio.Contracts.MeterReading;
using Kasio.Domain.MeterReadings;

namespace Kasio.Application.MeterReadings.Queries.GetMeterReadings;

public sealed record GetMeterReadingsQuery(
    Guid ActorUserId,
    MeterReadingStatus? Status,
    Guid? RoomId,
    int? Year,
    int? Month,
    int Page,
    int PageSize) : IQuery<PagedResponse<MeterReadingResponse>>;
