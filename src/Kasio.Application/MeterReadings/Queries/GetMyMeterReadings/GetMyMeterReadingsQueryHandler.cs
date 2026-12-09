using ErrorOr;
using Kasio.Application.Common.Interfaces;
using Kasio.Contracts.Common;
using Kasio.Contracts.MeterReading;
using MediatR;

namespace Kasio.Application.MeterReadings.Queries.GetMyMeterReadings;

public sealed class GetMyMeterReadingsQueryHandler(IMeterReadingReadModel readModel)
    : IRequestHandler<GetMyMeterReadingsQuery, ErrorOr<PagedResponse<MeterReadingResponse>>>
{
    public async Task<ErrorOr<PagedResponse<MeterReadingResponse>>> Handle(
        GetMyMeterReadingsQuery request, CancellationToken cancellationToken)
    {
        var page = Math.Max(1, request.Page);
        var pageSize = Math.Clamp(request.PageSize <= 0 ? 20 : request.PageSize, 1, 100);

        var (items, total) = await readModel.GetPageForRenterAsync(
            request.RenterUserId, request.Status, request.Year, request.Month,
            page, pageSize, cancellationToken);

        return new PagedResponse<MeterReadingResponse>(page, pageSize, total, items);
    }
}
