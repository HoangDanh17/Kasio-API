using Kasio.Application.Common.Messaging;
using Kasio.Contracts.Lease;

namespace Kasio.Application.LeaseTemplates.Commands.PublishLeaseTemplate;

public sealed record PublishLeaseTemplateCommand(Guid TemplateId, Guid ActorUserId)
    : ICommand<LeaseTemplateResponse>;
