namespace Kasio.Contracts.Report;

public sealed record TenantOverviewResponse(
    int TotalRooms,
    int OccupiedRooms,
    int VacantRooms,
    int MaintenanceRooms,
    int ActiveLeases,
    int ExpiringLeases,
    long RevenueThisMonth,
    long RevenueThisYear,
    int UnpaidInvoiceCount,
    int UnpaidRoomCount,
    long UnpaidAmount,
    int OpenTicketCount,
    IReadOnlyList<MonthlyRevenuePoint> MonthlyRevenue);
