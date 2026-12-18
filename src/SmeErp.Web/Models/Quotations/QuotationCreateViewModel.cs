using System.ComponentModel.DataAnnotations;

namespace SmeErp.Web.Models.Quotations;

public class QuotationCreateViewModel
{
    [Required(ErrorMessage = "Customer is required.")]
    [Display(Name = "Customer")]
    public int CustomerId { get; set; }

    [Required]
    [DataType(DataType.Date)]
    [Display(Name = "Quotation date")]
    public DateTime QuotationDate { get; set; } = DateTime.Today;

    [DataType(DataType.Date)]
    [Display(Name = "Valid until")]
    public DateTime? ValidUntil { get; set; }

    [StringLength(2000)]
    public string? Notes { get; set; }

    public List<QuotationLineFormViewModel> Lines { get; set; } = new() { new QuotationLineFormViewModel() };

    public IReadOnlyList<CustomerOption> Customers { get; set; } = Array.Empty<CustomerOption>();
    public IReadOnlyList<ProductOption> Products { get; set; } = Array.Empty<ProductOption>();
}

public sealed record CustomerOption(int Id, string Name);

public sealed record ProductOption(int Id, string Label, decimal UnitPrice, decimal GstPercent);