using System.ComponentModel.DataAnnotations;

namespace SmeErp.Web.Models.Catalog;

public class CustomerFormViewModel
{
    public int? Id { get; set; }

    [Required(ErrorMessage = "Name is required.")]
    [StringLength(200)]
    public string Name { get; set; } = string.Empty;

    [EmailAddress]
    [StringLength(256)]
    public string? Email { get; set; }

    [StringLength(50)]
    public string? Phone { get; set; }

    [StringLength(500)]
    [Display(Name = "Billing address")]
    public string? BillingAddress { get; set; }

    [StringLength(20)]
    [Display(Name = "GSTIN")]
    public string? Gstin { get; set; }

    [Display(Name = "Active")]
    public bool IsActive { get; set; } = true;
}