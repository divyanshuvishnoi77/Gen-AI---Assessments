using Microsoft.EntityFrameworkCore;
using SmeErp.Application.Abstractions.Identity;
using SmeErp.Application.Abstractions.Persistence;
using SmeErp.Application.Common;
using SmeErp.Application.Search;

namespace SmeErp.Infrastructure.Search;

public class SearchService : ISearchService
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;

    public SearchService(IApplicationDbContext context, ICurrentUserService currentUser)
    {
        _context = context;
        _currentUser = currentUser;
    }

    public async Task<ServiceResult<SearchResultsDto>> SearchAsync(
        string? query,
        CancellationToken cancellationToken = default)
    {
        if (!_currentUser.CompanyId.HasValue)
        {
            return ServiceResult<SearchResultsDto>.Failure("Company context is not available.");
        }

        var normalized = SearchQueryRules.NormalizeQuery(query);
        if (SearchQueryRules.IsQueryTooShort(normalized))
        {
            return ServiceResult<SearchResultsDto>.Success(
                SearchResultsDto.MinimumLengthRequired(normalized));
        }

        var term = normalized!;

        var productQuery = _context.Products.AsNoTracking().Where(p =>
            EF.Functions.Like(p.Name, $"%{term}%")
            || EF.Functions.Like(p.Sku, $"%{term}%")
            || (p.Barcode != null && EF.Functions.Like(p.Barcode, $"%{term}%")));

        var productCount = await productQuery.CountAsync(cancellationToken);
        var products = await productQuery
            .OrderBy(p => p.Name)
            .Take(SearchQueryRules.MaxResultsPerGroup)
            .Select(p => new SearchProductHit(p.Id, p.Name, p.Sku, p.Barcode))
            .ToListAsync(cancellationToken);

        var customerQuery = _context.Customers.AsNoTracking().Where(c =>
            EF.Functions.Like(c.Name, $"%{term}%")
            || (c.Email != null && EF.Functions.Like(c.Email, $"%{term}%"))
            || (c.Phone != null && EF.Functions.Like(c.Phone, $"%{term}%"))
            || (c.Gstin != null && EF.Functions.Like(c.Gstin, $"%{term}%"))
            || (c.BillingAddress != null && EF.Functions.Like(c.BillingAddress, $"%{term}%")));

        var customerCount = await customerQuery.CountAsync(cancellationToken);
        var customers = await customerQuery
            .OrderBy(c => c.Name)
            .Take(SearchQueryRules.MaxResultsPerGroup)
            .Select(c => new SearchCustomerHit(c.Id, c.Name, c.Email, c.Phone))
            .ToListAsync(cancellationToken);

        var quotationQuery = _context.Quotations.AsNoTracking().Where(q =>
            EF.Functions.Like(q.QuotationNumber, $"%{term}%")
            || EF.Functions.Like(q.Customer.Name, $"%{term}%"));

        var quotationCount = await quotationQuery.CountAsync(cancellationToken);
        var quotations = await quotationQuery
            .OrderByDescending(q => q.QuotationDateUtc)
            .Take(SearchQueryRules.MaxResultsPerGroup)
            .Select(q => new SearchQuotationHit(
                q.Id,
                q.QuotationNumber,
                q.QuotationDateUtc,
                q.Customer.Name,
                q.TotalAmount))
            .ToListAsync(cancellationToken);

        var results = new SearchResultsDto(
            term,
            RequiresMinimumLength: false,
            Message: null,
            new SearchResultGroup<SearchProductHit>(productCount, products),
            new SearchResultGroup<SearchCustomerHit>(customerCount, customers),
            new SearchResultGroup<SearchQuotationHit>(quotationCount, quotations));

        return ServiceResult<SearchResultsDto>.Success(results);
    }
}