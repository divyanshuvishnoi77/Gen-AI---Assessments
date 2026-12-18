using System.ComponentModel.DataAnnotations;

namespace SmeErp.Web.Models.Catalog;

public class ProductFormViewModel
{
    public int? Id { get; set; }

    [Required(ErrorMessage = "SKU is required.")]
    [StringLength(50)]
    [Display(Name = "SKU")]
    public string Sku { get; set; } = string.Empty;

    [StringLength(64)]
    [Display(Name = "Barcode")]
    public string? Barcode { get; set; }

    [Required(ErrorMessage = "Name is required.")]
    [StringLength(200)]
    public string Name { get; set; } = string.Empty;

    [StringLength(2000)]
    public string? Description { get; set; }

    [Range(typeof(decimal), "0", "999999999")]
    [Display(Name = "Unit price")]
    public decimal UnitPrice { get; set; }

    [Range(0, int.MaxValue)]
    [Display(Name = "Stock on hand")]
    public int QuantityOnHand { get; set; }

    [Range(typeof(decimal), "0", "100")]
    [Display(Name = "GST %")]
    public decimal GstPercent { get; set; } = 18m;

    [Display(Name = "Active")]
    public bool IsActive { get; set; } = true;
}