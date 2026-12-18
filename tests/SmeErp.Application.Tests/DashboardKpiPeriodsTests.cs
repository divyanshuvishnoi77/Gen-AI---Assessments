using SmeErp.Application.Dashboard;
using Xunit;

namespace SmeErp.Application.Tests;

public class DashboardKpiPeriodsTests
{
    [Fact]
    public void GetCurrentUtcMonthRange_returns_exclusive_end()
    {
        var now = new DateTime(2026, 12, 18, 15, 30, 0, DateTimeKind.Utc);
        var (start, end) = DashboardKpiPeriods.GetCurrentUtcMonthRange(now);

        Assert.Equal(new DateTime(2026, 12, 1, 0, 0, 0, DateTimeKind.Utc), start);
        Assert.Equal(new DateTime(2027, 1, 1, 0, 0, 0, DateTimeKind.Utc), end);
    }

    [Fact]
    public void IsUtcCalendarToday_compares_utc_dates_only()
    {
        var now = new DateTime(2026, 12, 18, 23, 0, 0, DateTimeKind.Utc);
        var quotationDate = new DateTime(2026, 12, 18, 1, 0, 0, DateTimeKind.Utc);

        Assert.True(DashboardKpiPeriods.IsUtcCalendarToday(quotationDate, now));
        Assert.False(DashboardKpiPeriods.IsUtcCalendarToday(quotationDate.AddDays(1), now));
    }
}