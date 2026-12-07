using SmeErp.Application.Abstractions.Identity;

namespace SmeErp.Infrastructure.Persistence;

/// <summary>
/// Used by <see cref="SmeErpDbContextFactory"/> only — no tenant filter during design-time migrations.
/// </summary>
internal sealed class DesignTimeCurrentUserService : ICurrentUserService
{
    public string? UserId => null;
    public string? Email => null;
    public string? DisplayName => null;
    public int? CompanyId => null;
    public bool IsAuthenticated => false;
    public IReadOnlyList<string> Roles => Array.Empty<string>();
}