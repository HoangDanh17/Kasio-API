#pragma warning disable MA0048
using ErrorOr;
using Kasio.Application.Common.Messaging;
using Kasio.Application.Invoices;
using Kasio.Contracts.Invoice;
using Kasio.Domain.Invoices;
using Kasio.Domain.Repositories;
using Kasio.Domain.Users;
using MediatR;

namespace Kasio.Application.Invoices.Commands.InvoiceActions;

public sealed record ConfirmInvoiceCommand(Guid InvoiceId, Guid ActorUserId) : ICommand<InvoiceResponse>;

public sealed record DisputeInvoiceCommand(Guid InvoiceId, Guid ActorUserId, string? Reason = null) : ICommand<InvoiceResponse>;

public sealed record SubmitInvoicePaymentCommand(Guid InvoiceId, Guid ActorUserId, string? ProofUrl = null) : ICommand<InvoiceResponse>;

public sealed record ConfirmInvoicePaymentCommand(Guid InvoiceId, Guid ActorUserId) : ICommand<InvoiceResponse>;

public sealed record RespondToDisputeCommand(Guid InvoiceId, Guid ActorUserId, string? Response) : ICommand<InvoiceResponse>;

public sealed record ExtendInvoiceDueDateCommand(Guid InvoiceId, Guid ActorUserId, int Days) : ICommand<InvoiceResponse>;

public sealed record VoidInvoiceCommand(Guid InvoiceId, Guid ActorUserId) : ICommand<InvoiceResponse>;

public sealed class InvoiceRenterActionsHandler(IInvoiceRepository invoiceRepository)
    : IRequestHandler<ConfirmInvoiceCommand, ErrorOr<InvoiceResponse>>,
      IRequestHandler<DisputeInvoiceCommand, ErrorOr<InvoiceResponse>>,
      IRequestHandler<SubmitInvoicePaymentCommand, ErrorOr<InvoiceResponse>>
{
    public Task<ErrorOr<InvoiceResponse>> Handle(
        ConfirmInvoiceCommand request, CancellationToken cancellationToken) =>
        ActAsync(request.InvoiceId, request.ActorUserId, invoice => invoice.ConfirmByRenter(), cancellationToken);

    public Task<ErrorOr<InvoiceResponse>> Handle(
        DisputeInvoiceCommand request, CancellationToken cancellationToken) =>
        ActAsync(request.InvoiceId, request.ActorUserId, invoice => invoice.Dispute(request.Reason), cancellationToken);

    public Task<ErrorOr<InvoiceResponse>> Handle(
        SubmitInvoicePaymentCommand request, CancellationToken cancellationToken) =>
        ActAsync(request.InvoiceId, request.ActorUserId, invoice => invoice.SubmitPayment(request.ProofUrl), cancellationToken);

    private async Task<ErrorOr<InvoiceResponse>> ActAsync(
        Guid invoiceId,
        Guid actorUserId,
        Func<Invoice, ErrorOr<Success>> action,
        CancellationToken cancellationToken)
    {
        var invoice = await invoiceRepository.GetByIdForRenterAsync(
            new InvoiceId(invoiceId), new UserId(actorUserId), cancellationToken);

        if (invoice is null)
            return InvoiceErrors.NotFound;

        var result = action(invoice);

        if (result.IsError)
            return result.Errors;

        return InvoiceMapping.ToResponse(invoice);
    }
}

public sealed class InvoiceOwnerActionsHandler(
    IInvoiceRepository invoiceRepository,
    IUserRepository userRepository)
    : IRequestHandler<ConfirmInvoicePaymentCommand, ErrorOr<InvoiceResponse>>,
      IRequestHandler<RespondToDisputeCommand, ErrorOr<InvoiceResponse>>,
      IRequestHandler<ExtendInvoiceDueDateCommand, ErrorOr<InvoiceResponse>>,
      IRequestHandler<VoidInvoiceCommand, ErrorOr<InvoiceResponse>>
{
    public async Task<ErrorOr<InvoiceResponse>> Handle(
        ConfirmInvoicePaymentCommand request, CancellationToken cancellationToken)
    {
        var invoice = await LoadAsync(request.InvoiceId, request.ActorUserId, cancellationToken);

        if (invoice.IsError)
            return invoice.Errors;

        var result = invoice.Value.ConfirmPayment();

        if (result.IsError)
            return result.Errors;

        return InvoiceMapping.ToResponse(invoice.Value);
    }

    public async Task<ErrorOr<InvoiceResponse>> Handle(
        RespondToDisputeCommand request, CancellationToken cancellationToken)
    {
        var invoice = await LoadAsync(request.InvoiceId, request.ActorUserId, cancellationToken);

        if (invoice.IsError)
            return invoice.Errors;

        var result = invoice.Value.RespondToDispute(request.Response);

        if (result.IsError)
            return result.Errors;

        return InvoiceMapping.ToResponse(invoice.Value);
    }

    public async Task<ErrorOr<InvoiceResponse>> Handle(
        ExtendInvoiceDueDateCommand request, CancellationToken cancellationToken)
    {
        var invoice = await LoadAsync(request.InvoiceId, request.ActorUserId, cancellationToken);

        if (invoice.IsError)
            return invoice.Errors;

        var result = invoice.Value.ExtendDueDate(request.Days);

        if (result.IsError)
            return result.Errors;

        return InvoiceMapping.ToResponse(invoice.Value);
    }

    public async Task<ErrorOr<InvoiceResponse>> Handle(
        VoidInvoiceCommand request, CancellationToken cancellationToken)
    {
        var invoice = await LoadAsync(request.InvoiceId, request.ActorUserId, cancellationToken);

        if (invoice.IsError)
            return invoice.Errors;

        var result = invoice.Value.Void();

        if (result.IsError)
            return result.Errors;

        return InvoiceMapping.ToResponse(invoice.Value);
    }

    private async Task<ErrorOr<Invoice>> LoadAsync(
        Guid invoiceId, Guid actorUserId, CancellationToken cancellationToken)
    {
        var actor = await userRepository.GetByIdAsync(new UserId(actorUserId), cancellationToken);

        if (actor is null)
            return UserErrors.ActorNotFound;

        if (!actor.IsActive)
            return UserErrors.AccountDisabled;

        if (actor.TenantId is not { } tenantId)
            return UserErrors.NoTenant;

        var invoice = await invoiceRepository.GetByIdForTenantAsync(
            new InvoiceId(invoiceId), tenantId, cancellationToken);

        return invoice is null ? InvoiceErrors.NotFound : invoice;
    }
}
