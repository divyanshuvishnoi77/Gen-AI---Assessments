using SmeErp.Application.Catalog.Customers;

namespace SmeErp.Web.Models.Catalog;

public class CustomerIndexViewModel
{
    public CustomerListResultDto List { get; set; } = new();
    public int Page { get; set; } = 1;
    public string? ErrorMessage { get; set; }
}