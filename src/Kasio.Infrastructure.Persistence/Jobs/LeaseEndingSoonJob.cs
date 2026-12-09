using Kasio.Application.Common.Interfaces;
using Kasio.Domain.Leases;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Kasio.Infrastructure.Persistence.Jobs;

/// <summary>Job hàng ngày: Lease còn ≤ 30 ngày thì chuyển EndingSoon (không tự Terminated).</summary>
public sealed class LeaseEndingSoonJob(
    KasioDbContext dbContext,
    IUnitOfWork unitOfWork,
    ILogger<LeaseEndingSoonJob> logger)
{
    public async Task RunAsync(CancellationToken cancellationToken = default)
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var threshold = today.AddDays(30);

        var leases = await dbContext.Leases
            .Where(lease => lease.Status == LeaseStatus.Active
                && lease.EndDate >= today
                && lease.EndDate <= threshold)
            .ToListAsync(cancellationToken);

        if (leases.Count == 0)
            return;

        await unitOfWork.BeginTransactionAsync(cancellationToken);

        try
        {
            var changed = 0;

            foreach (var lease in leases)
            {
                var result = lease.MarkEndingSoon(today);

                if (result.IsError)
                {
                    logger.LogInformation(
                        "Bỏ qua hợp đồng {LeaseId} khi chuyển EndingSoon: {Code}.",
                        lease.Id.Value, result.FirstError.Code);
                    continue;
                }

                changed++;
            }

            if (changed == 0)
            {
                await unitOfWork.RollbackAsync(cancellationToken);
                return;
            }

            await unitOfWork.SaveChangesAsync(cancellationToken);
            await unitOfWork.CommitAsync(cancellationToken);

            logger.LogInformation("Đã chuyển {Count} hợp đồng sang EndingSoon.", changed);
        }
        catch
        {
            await unitOfWork.RollbackAsync(CancellationToken.None);
            throw;
        }
    }
}
