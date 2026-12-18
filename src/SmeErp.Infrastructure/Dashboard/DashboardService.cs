using Microsoft.EntityFrameworkCore;
using SmeErp.Application.Abstractions.Identity;
using SmeErp.Application.Abstractions.Persistence;
using SmeErp.Application.Common;
using SmeErp.Application.Dashboard;

namespace SmeErp.Infrastructure.Dashboard;

public class DashboardService : IDashboardService
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;

    public DashboardService(IApplicationDbContext context, ICurrentUserService currentUser)
    {
        _context = context;
        _currentUser = currentUser;
    }

    public async Task<ServiceResult<DashboardKpisDto>> GetKpisAsync(CancellationToken cancellationToken = default)
    {
        if (!_currentUser.CompanyId.HasValue)
        {
            return ServiceResult<DashboardKpisDto>.Failure("Company context is not available.");
        }

        var utcNow = DateTime.UtcNow;
        var (monthStart, monthEnd) = DashboardKpiPeriods.GetCurrentUtcMonthRange(utcNow);
        var todayStart = utcNow.Date;
        var todayEnd = todayStart.AddDays(1);

        // Quotations have no CreatedAtUtc column yet; KPIs use QuotationDateUtc (documented in README/UI).
        var totalProducts = await _context.Products.CountAsync(cancellationToken);
        var totalActiveCustomers = await _context.Customers.CountAsync(c => c.IsActive, cancellationToken);
        var quotationsToday = await _context.Quotations.CountAsync(
            q => q.QuotationDateUtc >= todayStart && q.QuotationDateUtc < todayEnd,
            cancellationToken);

        var quotationValueThisMonth = await _context.Quotations
            .Where(q => q.QuotationDateUtc >= monthStart && q.QuotationDateUtc < monthEnd)
            .SumAsync(q => (decimal?)q.TotalAmount, cancellationToken) ?? 0m;

        return ServiceResult<DashboardKpisDto>.Success(new DashboardKpisDto(
            totalProducts,
            totalActiveCustomers,
            quotationsToday,
            quotationValueThisMonth));
    }
}