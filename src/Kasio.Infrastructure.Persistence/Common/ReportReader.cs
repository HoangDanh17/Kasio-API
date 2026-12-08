using Kasio.Application.Common.Interfaces;
using Kasio.Contracts.Report;
using Kasio.Domain.Invoices;
using Kasio.Domain.Leases;
using Kasio.Domain.Rooms;
using Kasio.Domain.Tenants;
using Kasio.Domain.Tickets;
using Microsoft.EntityFrameworkCore;

namespace Kasio.Infrastructure.Persistence.Common;

public sealed class ReportReader(KasioDbContext db) : IReportReader
{
    public async Task<TenantOverviewResponse> GetTenantOverviewAsync(
        TenantId tenantId, CancellationToken cancellationToken = default)
    {
        var now = DateTime.UtcNow;
        var today = DateOnly.FromDateTime(now);

        var totalRooms = await db.Rooms.AsNoTracking()
            .CountAsync(room => room.TenantId == tenantId, cancellationToken);
        var occupiedRooms = await CountRoomsAsync(tenantId, RoomStatus.Occupied, cancellationToken)
            + await CountRoomsAsync(tenantId, RoomStatus.Ending, cancellationToken);
        var vacantRooms = await CountRoomsAsync(tenantId, RoomStatus.Vacant, cancellationToken)
            + await CountRoomsAsync(tenantId, RoomStatus.Reserved, cancellationToken);
        var maintenanceRooms = await CountRoomsAsync(
            tenantId, RoomStatus.Maintenance, cancellationToken);

        var activeLeases = await db.Leases.AsNoTracking().CountAsync(
            lease => lease.TenantId == tenantId
                && (lease.Status == LeaseStatus.Active || lease.Status == LeaseStatus.EndingSoon),
            cancellationToken);
        var expiringLeases = await db.Leases.AsNoTracking().CountAsync(
            lease => lease.TenantId == tenantId
                && (lease.Status == LeaseStatus.Active || lease.Status == LeaseStatus.EndingSoon)
                && lease.EndDate <= today.AddDays(30),
            cancellationToken);

        var monthStart = new DateTime(now.Year, now.Month, 1, 0, 0, 0, DateTimeKind.Utc);
        var yearStart = new DateTime(now.Year, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        var revenueThisMonth = await SumPaidAsync(
            tenantId, monthStart, monthStart.AddMonths(1), cancellationToken);
        var revenueThisYear = await SumPaidAsync(
            tenantId, yearStart, yearStart.AddYears(1), cancellationToken);

        var monthlyRevenue = await GetMonthlyRevenueAsync(
            tenantId, monthStart, cancellationToken);

        var (unpaidCount, unpaidRoomCount, unpaidAmount) = await GetUnpaidAsync(
            tenantId, cancellationToken);

        var openTickets = await db.Tickets.AsNoTracking().CountAsync(
            ticket => ticket.TenantId == tenantId
                && (ticket.Status == TicketStatus.Open || ticket.Status == TicketStatus.InProgress),
            cancellationToken);

        return new TenantOverviewResponse(
            totalRooms,
            occupiedRooms,
            vacantRooms,
            maintenanceRooms,
            activeLeases,
            expiringLeases,
            revenueThisMonth,
            revenueThisYear,
            unpaidCount,
            unpaidRoomCount,
            unpaidAmount,
            openTickets,
            monthlyRevenue);
    }


    private async Task<IReadOnlyList<MonthlyRevenuePoint>> GetMonthlyRevenueAsync(
        TenantId tenantId, DateTime monthStart, CancellationToken cancellationToken)
    {
        var windowStart = monthStart.AddMonths(-5);
        var monthlyRows = await db.Invoices.AsNoTracking()
            .Where(invoice => invoice.TenantId == tenantId
                && invoice.Status == InvoiceStatus.Paid
                && invoice.PaidAt != null
                && invoice.PaidAt >= windowStart
                && invoice.PaidAt < monthStart.AddMonths(1))
            .GroupBy(invoice => new { invoice.PaidAt!.Value.Year, invoice.PaidAt.Value.Month })
            .Select(group => new
            {
                group.Key.Year,
                group.Key.Month,
                Revenue = group.Sum(invoice => invoice.RoomRent
                    + invoice.Electricity + invoice.Water
                    + invoice.ServiceFee + invoice.OtherFee),
            })
            .ToListAsync(cancellationToken);

        var lookup = monthlyRows.ToDictionary(
            row => (row.Year, row.Month), row => row.Revenue);

        var startIndex = (windowStart.Year * 12) + windowStart.Month;
        var endIndex = (monthStart.Year * 12) + monthStart.Month;
        var countRows = await db.Invoices.AsNoTracking()
            .Where(invoice => invoice.TenantId == tenantId
                && invoice.Status != InvoiceStatus.Void
                && (invoice.PeriodYear * 12) + invoice.PeriodMonth >= startIndex
                && (invoice.PeriodYear * 12) + invoice.PeriodMonth <= endIndex)
            .GroupBy(invoice => new { invoice.PeriodYear, invoice.PeriodMonth })
            .Select(group => new
            {
                group.Key.PeriodYear,
                group.Key.PeriodMonth,
                Count = group.Count(),
                Paid = group.Count(invoice => invoice.Status == InvoiceStatus.Paid),
            })
            .ToListAsync(cancellationToken);

        var countLookup = countRows.ToDictionary(
            row => (row.PeriodYear, row.PeriodMonth),
            row => (row.Count, row.Paid));

        return Enumerable.Range(0, 6)
            .Select(offset =>
            {
                var month = windowStart.AddMonths(offset);
                var counts = countLookup.GetValueOrDefault((month.Year, month.Month));

                return new MonthlyRevenuePoint(
                    month.Year,
                    month.Month,
                    lookup.GetValueOrDefault((month.Year, month.Month)),
                    counts.Item1,
                    counts.Item2);
            })
            .ToList();
    }

    private async Task<(int Count, int Rooms, long Amount)> GetUnpaidAsync(
        TenantId tenantId, CancellationToken cancellationToken)
    {
        var outstanding = db.Invoices.AsNoTracking().Where(
            invoice => invoice.TenantId == tenantId
                && (invoice.Status == InvoiceStatus.PendingRenterConfirmation
                    || invoice.Status == InvoiceStatus.Issued
                    || invoice.Status == InvoiceStatus.PaymentSubmitted
                    || invoice.Status == InvoiceStatus.Overdue
                    || invoice.Status == InvoiceStatus.Disputed));

        var count = await outstanding.CountAsync(cancellationToken);
        var rooms = await db.Rooms.AsNoTracking().CountAsync(
            room => room.TenantId == tenantId
                && outstanding.Any(invoice => invoice.RoomId == room.Id),
            cancellationToken);
        var amount = await outstanding.SumAsync(TotalExpression, cancellationToken);

        return (count, rooms, amount);
    }

    private Task<int> CountRoomsAsync(
        TenantId tenantId, RoomStatus status, CancellationToken cancellationToken) =>
        db.Rooms.AsNoTracking().CountAsync(
            room => room.TenantId == tenantId && room.Status == status,
            cancellationToken);

    private Task<long> SumPaidAsync(
        TenantId tenantId, DateTime from, DateTime to, CancellationToken cancellationToken) =>
        db.Invoices.AsNoTracking()
            .Where(invoice => invoice.TenantId == tenantId
                && invoice.Status == InvoiceStatus.Paid
                && invoice.PaidAt >= from
                && invoice.PaidAt < to)
            .SumAsync(TotalExpression, cancellationToken);

    private static System.Linq.Expressions.Expression<Func<Invoice, long>> TotalExpression =>
        invoice => invoice.RoomRent + invoice.Electricity + invoice.Water
            + invoice.ServiceFee + invoice.OtherFee;
}
