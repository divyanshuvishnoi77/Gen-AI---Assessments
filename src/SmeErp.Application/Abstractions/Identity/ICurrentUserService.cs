namespace SmeErp.Application.Abstractions.Identity;

public interface ICurrentUserService
{
    string? UserId { get; }

    string? Email { get; }

    string? DisplayName { get; }

    int? CompanyId { get; }

    bool IsAuthenticated { get; }

    IReadOnlyList<string> Roles { get; }
}