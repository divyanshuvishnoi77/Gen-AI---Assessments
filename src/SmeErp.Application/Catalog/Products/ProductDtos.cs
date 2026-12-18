namespace SmeErp.Application.Catalog.Products;

public sealed record ProductListItemDto(
    int Id,
    string Sku,
    string? Barcode,
    string Name,
    decimal UnitPrice,
    int QuantityOnHand,
    decimal GstPercent,
    bool IsActive);

public sealed class ProductListResultDto
{
    public IReadOnlyList<ProductListItemDto> Items { get; init; } = Array.Empty<ProductListItemDto>();
    public int Page { get; init; }
    public int PageSize { get; init; }
    public int TotalCount { get; init; }
    public string? Search { get; init; }
}

public sealed class ProductUpsertDto
{
    public string Sku { get; set; } = string.Empty;
    public string? Barcode { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal UnitPrice { get; set; }
    public int QuantityOnHand { get; set; }
    public decimal GstPercent { get; set; } = 18m;
    public bool IsActive { get; set; } = true;
}

public sealed record ProductDetailDto(
    int Id,
    string Sku,
    string? Barcode,
    string Name,
    string? Description,
    decimal UnitPrice,
    int QuantityOnHand,
    decimal GstPercent,
    bool IsActive);