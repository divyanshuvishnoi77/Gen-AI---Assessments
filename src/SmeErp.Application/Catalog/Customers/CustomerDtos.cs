namespace SmeErp.Application.Catalog.Customers;

public sealed record CustomerListItemDto(
    int Id,
    string Name,
    string? Email,
    string? Phone,
    string? Gstin,
    bool IsActive);

public sealed class CustomerListResultDto
{
    public IReadOnlyList<CustomerListItemDto> Items { get; init; } = Array.Empty<CustomerListItemDto>();
    public int Page { get; init; }
    public int PageSize { get; init; }
    public int TotalCount { get; init; }
}

public sealed class CustomerUpsertDto
{
    public string Name { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public string? BillingAddress { get; set; }
    public string? Gstin { get; set; }
    public bool IsActive { get; set; } = true;
}

public sealed record CustomerDetailDto(
    int Id,
    string Name,
    string? Email,
    string? Phone,
    string? BillingAddress,
    string? Gstin,
    bool IsActive);