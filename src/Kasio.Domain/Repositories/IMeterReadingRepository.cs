using Kasio.Domain.Leases;
using Kasio.Domain.MeterReadings;
using Kasio.Domain.Tenants;
using Kasio.Domain.Users;

namespace Kasio.Domain.Repositories;

public interface IMeterReadingRepository
{
    Task AddAsync(MeterReading reading, CancellationToken cancellationToken = default);
    Task<MeterReading?> GetByIdAsync(
        MeterReadingId id, CancellationToken cancellationToken = default);
    Task<MeterReading?> GetByIdForTenantAsync(
        MeterReadingId id, TenantId tenantId, CancellationToken cancellationToken = default);
    Task<MeterReading?> GetByIdForRenterAsync(
        MeterReadingId id, UserId renterId, CancellationToken cancellationToken = default);
    Task<MeterReading?> GetLatestForLeaseAsync(
        LeaseId leaseId, CancellationToken cancellationToken = default);
    Task<bool> ExistsForPeriodAsync(
        LeaseId leaseId, int year, int month, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<MeterReading>> GetPageForTenantAsync(
        TenantId tenantId, MeterReadingStatus? status, Guid? roomId,
        int? year, int? month, int page, int pageSize,
        CancellationToken cancellationToken = default);
    Task<int> CountForTenantAsync(
        TenantId tenantId, MeterReadingStatus? status, Guid? roomId,
        int? year, int? month, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<MeterReading>> GetPageForRenterAsync(
        UserId renterId, MeterReadingStatus? status,
        int? year, int? month, int page, int pageSize,
        CancellationToken cancellationToken = default);
    Task<int> CountForRenterAsync(
        UserId renterId, MeterReadingStatus? status,
        int? year, int? month, CancellationToken cancellationToken = default);
}
