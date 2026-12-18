using SmeErp.Domain.Entities;

namespace SmeErp.Application.Quotations;

public sealed class QuotationLineInputDto
{
    public int ProductId { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal DiscountPercent { get; set; }
    public decimal GstPercent { get; set; }
}

public sealed class QuotationCreateDto
{
    public int CustomerId { get; set; }
    public DateTime QuotationDate { get; set; }
    public DateTime? ValidUntil { get; set; }
    public string? Notes { get; set; }
    public IReadOnlyList<QuotationLineInputDto> Lines { get; set; } = Array.Empty<QuotationLineInputDto>();
}

public sealed record QuotationListItemDto(
    int Id,
    string QuotationNumber,
    string CustomerName,
    DateTime QuotationDateUtc,
    QuotationStatus Status,
    decimal TotalAmount);

public sealed class QuotationListResultDto
{
    public IReadOnlyList<QuotationListItemDto> Items { get; init; } = Array.Empty<QuotationListItemDto>();
    public int Page { get; init; }
    public int PageSize { get; init; }
    public int TotalCount { get; init; }
}

public sealed record QuotationLineDetailDto(
    int ProductId,
    string ProductName,
    string Sku,
    int Quantity,
    decimal UnitPrice,
    decimal DiscountPercent,
    decimal GstPercent,
    decimal TaxAmount,
    decimal TotalAmount);

public sealed record QuotationDetailDto(
    int Id,
    string QuotationNumber,
    int CustomerId,
    string CustomerName,
    string? CustomerBillingAddress,
    string? CustomerGstin,
    DateTime QuotationDateUtc,
    DateTime? ValidUntilUtc,
    QuotationStatus Status,
    decimal DiscountAmount,
    decimal Subtotal,
    decimal TaxAmount,
    decimal TotalAmount,
    string? Notes,
    IReadOnlyList<QuotationLineDetailDto> Lines);