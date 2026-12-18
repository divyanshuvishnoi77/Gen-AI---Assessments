using SmeErp.Application.Quotations;

namespace SmeErp.Web.Models.Quotations;

public class QuotationIndexViewModel
{
    public QuotationListResultDto List { get; set; } = new();
    public int Page { get; set; } = 1;
    public string? ErrorMessage { get; set; }
}