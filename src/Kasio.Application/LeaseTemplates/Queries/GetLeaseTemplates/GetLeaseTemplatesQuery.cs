using Kasio.Application.Common.Messaging;
using Kasio.Contracts.Lease;
using Kasio.Domain.Leases;

namespace Kasio.Application.LeaseTemplates.Queries.GetLeaseTemplates;

public sealed record GetLeaseTemplatesQuery(
    LeaseTemplateScope Scope,
    Guid ActorUserId) : IQuery<IReadOnlyList<LeaseTemplateResponse>>;
