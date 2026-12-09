#pragma warning disable MA0051
using Kasio.Application.Common.Emails;
using Kasio.Application.Common.Interfaces;
using Kasio.Domain.Invoices;
using Kasio.Domain.Notifications;
using Kasio.Domain.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace Kasio.Infrastructure.Persistence.Jobs;

/// <summary>
/// Nhắc hóa đơn qua email: ngay sau khi phát hành, trước hạn 1 ngày và khi quá hạn.
/// Cờ trên Invoice bảo đảm mỗi loại chỉ gửi một lần; lỗi SMTP thì lần chạy sau gửi lại.
/// </summary>
public sealed class InvoiceReminderJob(
    KasioDbContext dbContext,
    IEmailSender emailSender,
    INotificationRepository notificationRepository,
    IConfiguration configuration,
    ILogger<InvoiceReminderJob> logger)
{
    public async Task RunAsync(CancellationToken cancellationToken = default)
    {
        var now = DateTime.UtcNow;
        var today = DateOnly.FromDateTime(now);
        var tomorrow = today.AddDays(1);

        var issued = await dbContext.Invoices
            .Where(invoice => invoice.Status == InvoiceStatus.Issued
                && invoice.IssuedReminderSentAt == null)
            .ToListAsync(cancellationToken);

        var dueSoon = await dbContext.Invoices
            .Where(invoice => invoice.Status == InvoiceStatus.Issued
                && invoice.DueDate == tomorrow
                && invoice.DueReminderSentAt == null)
            .ToListAsync(cancellationToken);

        var overdue = await dbContext.Invoices
            .Where(invoice => invoice.Status == InvoiceStatus.Overdue
                && invoice.OverdueReminderSentAt == null)
            .ToListAsync(cancellationToken);

        if (issued.Count == 0 && dueSoon.Count == 0 && overdue.Count == 0)
            return;

        var leaseIds = issued
            .Concat(dueSoon)
            .Concat(overdue)
            .Select(invoice => invoice.LeaseId)
            .Distinct()
            .ToList();

        var leases = await dbContext.Leases
            .AsNoTracking()
            .Where(lease => leaseIds.Contains(lease.Id))
            .ToDictionaryAsync(lease => lease.Id, cancellationToken);

        var baseUrl = configuration["App:WebBaseUrl"]?.TrimEnd('/');
        var link = string.IsNullOrWhiteSpace(baseUrl)
            ? "/renter/invoices"
            : $"{baseUrl}/renter/invoices";

        var sent = 0;

        foreach (var invoice in issued)
            sent += await SendAsync(invoice, leases, link, InvoiceReminderKind.Issued, now, cancellationToken);

        foreach (var invoice in dueSoon)
            sent += await SendAsync(invoice, leases, link, InvoiceReminderKind.DueSoon, now, cancellationToken);

        foreach (var invoice in overdue)
            sent += await SendAsync(invoice, leases, link, InvoiceReminderKind.Overdue, now, cancellationToken);

        if (sent > 0)
        {
            await dbContext.SaveChangesAsync(cancellationToken);
            logger.LogInformation("Đã gửi {Count} email nhắc hóa đơn.", sent);
        }
    }

    private async Task<int> SendAsync(
        Invoice invoice,
        IReadOnlyDictionary<Kasio.Domain.Leases.LeaseId, Kasio.Domain.Leases.Lease> leases,
        string link,
        InvoiceReminderKind kind,
        DateTime now,
        CancellationToken cancellationToken)
    {
        if (!leases.TryGetValue(invoice.LeaseId, out var lease))
            return 0;

        try
        {
            var message = InvoiceReminderEmail.Build(invoice, lease, link, kind);
            await emailSender.SendAsync(
                lease.RenterEmail, message.Subject, message.HtmlBody, cancellationToken);

            if (lease.RepresentativeUserId is { } renterId)
            {
                var (title, body) = kind switch
                {
                    InvoiceReminderKind.DueSoon => (
                        "Hóa đơn sắp đến hạn",
                        $"Hóa đơn phòng {invoice.RoomCode} kỳ {invoice.PeriodMonth:00}/{invoice.PeriodYear} đến hạn ngày {invoice.DueDate:dd/MM/yyyy}."),
                    InvoiceReminderKind.Overdue => (
                        "Hóa đơn quá hạn",
                        $"Hóa đơn phòng {invoice.RoomCode} kỳ {invoice.PeriodMonth:00}/{invoice.PeriodYear} đã quá hạn. Liên hệ chủ trọ/nhân viên để được hỗ trợ gia hạn."),
                    _ => (
                        "Hóa đơn đã phát hành",
                        $"Hóa đơn phòng {invoice.RoomCode} kỳ {invoice.PeriodMonth:00}/{invoice.PeriodYear} đã phát hành, hạn đóng {invoice.DueDate:dd/MM/yyyy}.")
                };

                await notificationRepository.AddAsync(
                    Notification.Create(
                        renterId,
                        invoice.TenantId,
                        kind switch
                        {
                            InvoiceReminderKind.DueSoon => NotificationType.InvoiceDueSoon,
                            InvoiceReminderKind.Overdue => NotificationType.InvoiceOverdue,
                            _ => NotificationType.InvoiceIssued
                        },
                        title,
                        body,
                        "/renter/invoices",
                        now),
                    cancellationToken);
            }

            switch (kind)
            {
                case InvoiceReminderKind.DueSoon:
                    invoice.MarkDueReminderSent(now);
                    break;
                case InvoiceReminderKind.Overdue:
                    invoice.MarkOverdueReminderSent(now);
                    break;
                default:
                    invoice.MarkIssuedReminderSent(now);
                    break;
            }

            return 1;
        }
        catch (Exception exception)
        {
            logger.LogWarning(
                exception,
                "Không gửi được email nhắc hóa đơn {InvoiceId} ({Kind}); sẽ thử lại.",
                invoice.Id.Value, kind);
            return 0;
        }
    }
}
