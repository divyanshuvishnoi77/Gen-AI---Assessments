using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmeErp.Application.Search;
using SmeErp.Web.Models.Search;

namespace SmeErp.Web.Controllers;

[Authorize]
public class SearchController : Controller
{
    private readonly ISearchService _searchService;

    public SearchController(ISearchService searchService)
    {
        _searchService = searchService;
    }

    [HttpGet]
    public async Task<IActionResult> Index(string? q, CancellationToken cancellationToken)
    {
        var result = await _searchService.SearchAsync(q, cancellationToken);
        if (!result.Succeeded || result.Value is null)
        {
            return View(new SearchIndexViewModel
            {
                Query = q,
                ErrorMessage = string.Join(" ", result.Errors),
            });
        }

        var data = result.Value;
        return View(new SearchIndexViewModel
        {
            Query = data.Query,
            RequiresMinimumLength = data.RequiresMinimumLength,
            Message = data.Message,
            Products = data.Products,
            Customers = data.Customers,
            Quotations = data.Quotations,
        });
    }
}