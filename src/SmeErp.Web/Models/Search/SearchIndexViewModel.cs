using SmeErp.Application.Search;

namespace SmeErp.Web.Models.Search;

public class SearchIndexViewModel
{
    public string? Query { get; set; }

    public bool RequiresMinimumLength { get; set; }

    public string? Message { get; set; }

    public string? ErrorMessage { get; set; }

    public SearchResultGroup<SearchProductHit> Products { get; set; } =
        new(0, Array.Empty<SearchProductHit>());

    public SearchResultGroup<SearchCustomerHit> Customers { get; set; } =
        new(0, Array.Empty<SearchCustomerHit>());

    public SearchResultGroup<SearchQuotationHit> Quotations { get; set; } =
        new(0, Array.Empty<SearchQuotationHit>());

    public bool HasSearched =>
        !RequiresMinimumLength && !string.IsNullOrWhiteSpace(Query);

    public int TotalMatches =>
        Products.MatchCount + Customers.MatchCount + Quotations.MatchCount;
}