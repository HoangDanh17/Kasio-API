using Kasio.Application.Common.Messaging;
using Kasio.Contracts.Lease;
using Kasio.Domain.Leases;

namespace Kasio.Application.LeaseTemplates.Commands.CreateLeaseTemplate;

public sealed record CreateLeaseTemplateCommand(
    LeaseTemplateScope Scope,
    string Code,
    string Name,
    string Body,
    Guid ActorUserId) : ICommand<LeaseTemplateResponse>;
