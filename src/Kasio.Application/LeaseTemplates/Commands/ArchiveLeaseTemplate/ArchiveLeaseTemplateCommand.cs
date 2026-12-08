using Kasio.Application.Common.Messaging;
using Kasio.Contracts.Lease;

namespace Kasio.Application.LeaseTemplates.Commands.ArchiveLeaseTemplate;

public sealed record ArchiveLeaseTemplateCommand(Guid TemplateId, Guid ActorUserId)
    : ICommand<LeaseTemplateResponse>;
