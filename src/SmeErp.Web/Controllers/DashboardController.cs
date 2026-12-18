using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmeErp.Application.Dashboard;
using SmeErp.Web.Models.Dashboard;

namespace SmeErp.Web.Controllers;

[Authorize]
public class DashboardController : Controller
{
    private readonly IDashboardService _dashboardService;

    public DashboardController(IDashboardService dashboardService)
    {
        _dashboardService = dashboardService;
    }

    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var result = await _dashboardService.GetKpisAsync(cancellationToken);
        if (!result.Succeeded || result.Value is null)
        {
            return View(new DashboardIndexViewModel
            {
                ErrorMessage = string.Join(" ", result.Errors),
            });
        }

        var kpis = result.Value;
        return View(new DashboardIndexViewModel
        {
            TotalProducts = kpis.TotalProducts,
            TotalActiveCustomers = kpis.TotalActiveCustomers,
            QuotationsToday = kpis.QuotationsToday,
            QuotationValueThisMonth = kpis.QuotationValueThisMonth,
        });
    }
}