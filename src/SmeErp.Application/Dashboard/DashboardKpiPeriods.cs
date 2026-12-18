namespace SmeErp.Application.Dashboard;

public static class DashboardKpiPeriods
{
    /// <summary>
    /// Inclusive start and exclusive end of the current UTC calendar month.
    /// </summary>
    public static (DateTime MonthStartUtc, DateTime MonthEndExclusiveUtc) GetCurrentUtcMonthRange(DateTime utcNow)
    {
        var monthStart = new DateTime(utcNow.Year, utcNow.Month, 1, 0, 0, 0, DateTimeKind.Utc);
        return (monthStart, monthStart.AddMonths(1));
    }

    public static bool IsUtcCalendarToday(DateTime valueUtc, DateTime utcNow) =>
        valueUtc.Date == utcNow.Date;
}