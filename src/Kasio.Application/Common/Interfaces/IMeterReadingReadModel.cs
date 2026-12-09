using Kasio.Application.Common.ReadModels;
using Kasio.Contracts.MeterReading;
using Kasio.Domain.MeterReadings;

namespace Kasio.Application.Common.Interfaces;

public interface IMeterReadingReadModel
{
    Task UpsertAsync(MeterReadingReadDocument document, CancellationToken cancellationToken = default);

    Task<(IReadOnlyList<MeterReadingResponse> Items, int Total)> GetPageForTenantAsync(
        Guid tenantId, MeterReadingStatus? status, Guid? roomId,
        int? year, int? month, int page, int pageSize,
        CancellationToken cancellationToken = default);

    Task<(IReadOnlyList<MeterReadingResponse> Items, int Total)> GetPageForRenterAsync(
        Guid renterId, MeterReadingStatus? status,
        int? year, int? month, int page, int pageSize,
        CancellationToken cancellationToken = default);
}
