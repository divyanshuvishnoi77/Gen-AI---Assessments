using Microsoft.AspNetCore.Mvc;
using SmeErp.Application.Settings;

namespace SmeErp.Web.ViewComponents;

public class CompanyBrandingViewComponent : ViewComponent
{
    private readonly ICompanySettingsService _settingsService;

    public CompanyBrandingViewComponent(ICompanySettingsService settingsService)
    {
        _settingsService = settingsService;
    }

    public async Task<IViewComponentResult> InvokeAsync()
    {
        var result = await _settingsService.GetAsync(HttpContext.RequestAborted);
        var color = result.Succeeded && result.Value is not null
            ? result.Value.PrimaryColorHex
            : CompanySettingsDefaults.DefaultPrimaryColorHex;

        return View(model: color);
    }
}