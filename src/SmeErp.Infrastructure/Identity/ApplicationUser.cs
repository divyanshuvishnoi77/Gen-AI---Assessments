using Microsoft.AspNetCore.Identity;
using SmeErp.Shared.Constants;

namespace SmeErp.Infrastructure.Identity;

public class ApplicationUser : IdentityUser
{
    public string? DisplayName { get; set; }

    /// <summary>
    /// Tenant key — maps to <see cref="Domain.Entities.CompanySettings.Id"/> for the demo single-company model.
    /// </summary>
    public int CompanyId { get; set; } = SeedConstants.CompanySettingsId;
}