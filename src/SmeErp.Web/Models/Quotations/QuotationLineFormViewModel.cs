using System.ComponentModel.DataAnnotations;

namespace SmeErp.Web.Models.Quotations;

public class QuotationLineFormViewModel
{
    [Required]
    [Display(Name = "Product")]
    public int ProductId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Quantity must be greater than zero.")]
    public int Quantity { get; set; } = 1;

    [Range(typeof(decimal), "0", "999999999")]
    [Display(Name = "Unit price")]
    public decimal UnitPrice { get; set; }

    [Range(typeof(decimal), "0", "100")]
    [Display(Name = "Discount %")]
    public decimal DiscountPercent { get; set; }

    [Range(typeof(decimal), "0", "100")]
    [Display(Name = "GST %")]
    public decimal GstPercent { get; set; } = 18m;
}