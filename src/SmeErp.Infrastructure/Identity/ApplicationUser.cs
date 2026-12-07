using Microsoft.AspNetCore.Identity;

namespace SmeErp.Infrastructure.Identity;

public class ApplicationUser : IdentityUser
{
    public string? DisplayName { get; set; }
}