using SmeErp.Application.Catalog.Products;

namespace SmeErp.Web.Models.Catalog;

public class ProductIndexViewModel
{
    public ProductListResultDto List { get; set; } = new();
    public string? Search { get; set; }
    public int Page { get; set; } = 1;
    public string? ErrorMessage { get; set; }
}