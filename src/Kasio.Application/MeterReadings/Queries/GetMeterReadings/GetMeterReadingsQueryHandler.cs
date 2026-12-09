using ErrorOr;
using Kasio.Application.Common.Interfaces;
using Kasio.Contracts.Common;
using Kasio.Contracts.MeterReading;
using Kasio.Domain.Repositories;
using Kasio.Domain.Users;
using MediatR;

namespace Kasio.Application.MeterReadings.Queries.GetMeterReadings;

public sealed class GetMeterReadingsQueryHandler(
    IUserRepository userRepository,
    IMeterReadingReadModel readModel)
    : IRequestHandler<GetMeterReadingsQuery, ErrorOr<PagedResponse<MeterReadingResponse>>>
{
    public async Task<ErrorOr<PagedResponse<MeterReadingResponse>>> Handle(
        GetMeterReadingsQuery request, CancellationToken cancellationToken)
    {
        var actor = await userRepository.GetByIdAsync(
            new UserId(request.ActorUserId), cancellationToken);

        if (actor is null)
            return UserErrors.ActorNotFound;

        if (!actor.IsActive)
            return UserErrors.AccountDisabled;

        if (actor.TenantId is not { } tenantId)
            return UserErrors.NoTenant;

        var page = Math.Max(1, request.Page);
        var pageSize = Math.Clamp(request.PageSize <= 0 ? 20 : request.PageSize, 1, 100);

        var (items, total) = await readModel.GetPageForTenantAsync(
            tenantId.Value, request.Status, request.RoomId,
            request.Year, request.Month, page, pageSize, cancellationToken);

        return new PagedResponse<MeterReadingResponse>(page, pageSize, total, items);
    }
}
