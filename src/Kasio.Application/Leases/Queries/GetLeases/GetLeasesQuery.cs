using Kasio.Application.Common.Messaging;
using Kasio.Contracts.Common;
using Kasio.Contracts.Lease;
using Kasio.Domain.Leases;

namespace Kasio.Application.Leases.Queries.GetLeases;

public sealed record GetLeasesQuery(
    Guid ActorUserId,
    LeaseStatus? Status,
    string? Search,
    int Page,
    int PageSize) : IQuery<PagedResponse<LeaseResponse>>;
