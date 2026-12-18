using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmeErp.Application.Settings;
using SmeErp.Shared.Constants;
using SmeErp.Web.Models.Settings;

namespace SmeErp.Web.Controllers;

[Authorize]
public class SettingsController : Controller
{
    private readonly ICompanySettingsService _settingsService;

    public SettingsController(ICompanySettingsService settingsService)
    {
        _settingsService = settingsService;
    }

    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var result = await _settingsService.GetAsync(cancellationToken);
        if (!result.Succeeded || result.Value is null)
        {
            return View(new CompanySettingsViewModel
            {
                CanEdit = User.IsInRole(SeedConstants.AdminRole),
                PrimaryColorHex = CompanySettingsDefaults.DefaultPrimaryColorHex,
            });
        }

        return View(ToViewModel(result.Value, User.IsInRole(SeedConstants.AdminRole)));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = SeedConstants.AdminRole)]
    public async Task<IActionResult> Index(CompanySettingsViewModel model, CancellationToken cancellationToken)
    {
        model.CanEdit = true;
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var dto = new CompanySettingsUpdateDto
        {
            CompanyName = model.CompanyName,
            Tagline = model.Tagline,
            AddressLine1 = model.AddressLine1,
            AddressLine2 = model.AddressLine2,
            City = model.City,
            State = model.State,
            PostalCode = model.PostalCode,
            Country = model.Country,
            Gstin = model.Gstin,
            Pan = model.Pan,
            Phone = model.Phone,
            Email = model.Email,
            Website = model.Website,
            DefaultQuotationTerms = model.DefaultQuotationTerms,
            FooterText = model.FooterText,
            PrimaryColorHex = model.PrimaryColorHex,
        };

        var result = await _settingsService.UpdateAsync(dto, cancellationToken);
        if (!result.Succeeded)
        {
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error);
            }

            return View(model);
        }

        TempData["Success"] = "Company settings saved.";
        return RedirectToAction(nameof(Index));
    }

    private static CompanySettingsViewModel ToViewModel(CompanySettingsDto dto, bool canEdit) =>
        new()
        {
            CanEdit = canEdit,
            CompanyName = dto.CompanyName,
            Tagline = dto.Tagline,
            AddressLine1 = dto.AddressLine1,
            AddressLine2 = dto.AddressLine2,
            City = dto.City,
            State = dto.State,
            PostalCode = dto.PostalCode,
            Country = dto.Country,
            Gstin = dto.Gstin,
            Pan = dto.Pan,
            Phone = dto.Phone,
            Email = dto.Email,
            Website = dto.Website,
            DefaultQuotationTerms = dto.DefaultQuotationTerms,
            FooterText = dto.FooterText,
            PrimaryColorHex = dto.PrimaryColorHex,
        };
}