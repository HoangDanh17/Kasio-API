using Kasio.Application.Common.Messaging;
using Kasio.Contracts.Lease;

namespace Kasio.Application.LeaseTemplates.Queries.GetAvailableLeaseTemplates;

public sealed record GetAvailableLeaseTemplatesQuery(Guid ActorUserId)
    : IQuery<IReadOnlyList<LeaseTemplateResponse>>;
