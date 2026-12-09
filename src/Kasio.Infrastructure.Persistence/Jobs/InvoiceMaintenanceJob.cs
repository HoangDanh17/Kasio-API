using Kasio.Application.Common.Interfaces;
using Kasio.Domain.Invoices;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Kasio.Infrastructure.Persistence.Jobs;

/// <summary>
/// Job định kỳ: tự phát hành hóa đơn quá 72 giờ chưa được Renter xác nhận
/// và chuyển hóa đơn quá hạn sang Overdue. Idempotent theo trạng thái domain.
/// </summary>
public sealed class InvoiceMaintenanceJob(
    KasioDbContext dbContext,
    IUnitOfWork unitOfWork,
    ILogger<InvoiceMaintenanceJob> logger)
{
    public async Task RunAsync(CancellationToken cancellationToken = default)
    {
        var now = DateTime.UtcNow;
        var today = DateOnly.FromDateTime(now);

        var pending = await dbContext.Invoices
            .Where(invoice => invoice.Status == InvoiceStatus.PendingRenterConfirmation
                && invoice.CreatedAt <= now.AddHours(-72))
            .ToListAsync(cancellationToken);

        var issued = await dbContext.Invoices
            .Where(invoice => invoice.Status == InvoiceStatus.Issued
                && invoice.DueDate < today)
            .ToListAsync(cancellationToken);

        if (pending.Count == 0 && issued.Count == 0)
            return;

        await unitOfWork.BeginTransactionAsync(cancellationToken);

        try
        {
            foreach (var invoice in pending)
            {
                var result = invoice.MarkUnconfirmedIssued(now);

                if (result.IsError)
                    logger.LogInformation(
                        "Bỏ qua hóa đơn {InvoiceId} khi tự phát hành: {Code}.",
                        invoice.Id.Value, result.FirstError.Code);
            }

            foreach (var invoice in issued)
            {
                var result = invoice.MarkOverdue();

                if (result.IsError)
                    logger.LogInformation(
                        "Bỏ qua hóa đơn {InvoiceId} khi chuyển quá hạn: {Code}.",
                        invoice.Id.Value, result.FirstError.Code);
            }

            await unitOfWork.SaveChangesAsync(cancellationToken);
            await unitOfWork.CommitAsync(cancellationToken);

            logger.LogInformation(
                "Invoice maintenance: {Unconfirmed} hóa đơn tự phát hành, {Overdue} hóa đơn quá hạn.",
                pending.Count, issued.Count);
        }
        catch
        {
            await unitOfWork.RollbackAsync(CancellationToken.None);
            throw;
        }
    }
}
