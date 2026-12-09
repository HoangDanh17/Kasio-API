using Kasio.Application.Common.ReadModels;

namespace Kasio.Application.Common.Interfaces;

public interface IAuditLogReadModel
{
    Task UpsertAsync(AuditLogReadDocument document, CancellationToken cancellationToken = default);
    Task<(IReadOnlyList<AuditLogReadDocument> Items, int TotalCount)> SearchAsync(
        AuditLogSearchCriteria criteria, CancellationToken cancellationToken = default);
    Task<AuditLogReadDocument?> GetByIdAsync(
        Guid id, CancellationToken cancellationToken = default);
}
