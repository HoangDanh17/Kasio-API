using Kasio.Application.Common.Messaging;
using Kasio.Contracts.Lease;

namespace Kasio.Application.Leases.Queries.GetLeaseById;

public sealed record GetLeaseByIdQuery(Guid LeaseId, Guid ActorUserId) : IQuery<LeaseResponse>;
