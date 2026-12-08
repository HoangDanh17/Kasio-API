using Kasio.Application.Common.Messaging;
using Kasio.Contracts.Common;
using Kasio.Contracts.Lease;

namespace Kasio.Application.Leases.Queries.GetMyLeases;

public sealed record GetMyLeasesQuery(
    Guid ActorUserId, int Page, int PageSize) : IQuery<PagedResponse<LeaseResponse>>;
