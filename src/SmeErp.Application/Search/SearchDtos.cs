namespace SmeErp.Application.Search;

public sealed record SearchProductHit(int Id, string Name, string Sku, string? Barcode);

public sealed record SearchCustomerHit(int Id, string Name, string? Email, string? Phone);

public sealed record SearchQuotationHit(
    int Id,
    string QuotationNumber,
    DateTime QuotationDateUtc,
    string CustomerName,
    decimal TotalAmount);

public sealed record SearchResultGroup<T>(int MatchCount, IReadOnlyList<T> Items);

public sealed record SearchResultsDto(
    string? Query,
    bool RequiresMinimumLength,
    string? Message,
    SearchResultGroup<SearchProductHit> Products,
    SearchResultGroup<SearchCustomerHit> Customers,
    SearchResultGroup<SearchQuotationHit> Quotations)
{
    public static SearchResultsDto MinimumLengthRequired(string? query) =>
        new(
            query,
            RequiresMinimumLength: true,
            Message: "Enter at least 2 characters to search.",
            Products: EmptyProducts(),
            Customers: EmptyCustomers(),
            Quotations: EmptyQuotations());

    public static SearchResultsDto Empty(string query) =>
        new(
            query,
            RequiresMinimumLength: false,
            Message: null,
            Products: EmptyProducts(),
            Customers: EmptyCustomers(),
            Quotations: EmptyQuotations());

    private static SearchResultGroup<SearchProductHit> EmptyProducts() =>
        new(0, Array.Empty<SearchProductHit>());

    private static SearchResultGroup<SearchCustomerHit> EmptyCustomers() =>
        new(0, Array.Empty<SearchCustomerHit>());

    private static SearchResultGroup<SearchQuotationHit> EmptyQuotations() =>
        new(0, Array.Empty<SearchQuotationHit>());
}