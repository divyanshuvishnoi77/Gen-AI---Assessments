using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using SmeErp.Application.Abstractions.Identity;
using SmeErp.Shared.Constants;

namespace SmeErp.Infrastructure.Identity;

public class CurrentUserService : ICurrentUserService
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public CurrentUserService(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    private ClaimsPrincipal? User => _httpContextAccessor.HttpContext?.User;

    public string? UserId =>
        User?.FindFirstValue(ClaimTypes.NameIdentifier);

    public string? Email =>
        User?.FindFirstValue(ClaimTypes.Email) ?? User?.Identity?.Name;

    public string? DisplayName =>
        User?.FindFirstValue(ClaimTypes.GivenName)
        ?? User?.FindFirstValue("display_name");

    public int? CompanyId
    {
        get
        {
            var raw = User?.FindFirstValue(TenantConstants.CompanyIdClaimType);
            return int.TryParse(raw, out var id) ? id : null;
        }
    }

    public bool IsAuthenticated =>
        User?.Identity?.IsAuthenticated == true;

    public IReadOnlyList<string> Roles =>
        User?.FindAll(ClaimTypes.Role).Select(c => c.Value).ToList()
        ?? (IReadOnlyList<string>)Array.Empty<string>();
}