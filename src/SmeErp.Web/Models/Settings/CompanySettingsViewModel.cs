using System.ComponentModel.DataAnnotations;

namespace SmeErp.Web.Models.Settings;

public class CompanySettingsViewModel
{
    public bool CanEdit { get; set; }

    [Display(Name = "Company name")]
    [Required]
    public string CompanyName { get; set; } = string.Empty;

    public string? Tagline { get; set; }

    [Display(Name = "Address line 1")]
    public string? AddressLine1 { get; set; }

    [Display(Name = "Address line 2")]
    public string? AddressLine2 { get; set; }

    public string? City { get; set; }
    public string? State { get; set; }

    [Display(Name = "Postal / PIN code")]
    public string? PostalCode { get; set; }

    public string? Country { get; set; }

    [Display(Name = "GSTIN")]
    public string? Gstin { get; set; }

    [Display(Name = "PAN")]
    public string? Pan { get; set; }

    public string? Phone { get; set; }
    public string? Email { get; set; }
    public string? Website { get; set; }

    [Display(Name = "Default quotation terms")]
    public string? DefaultQuotationTerms { get; set; }

    [Display(Name = "Invoice / quotation footer")]
    public string? FooterText { get; set; }

    [Display(Name = "Primary brand color")]
    public string PrimaryColorHex { get; set; } = "#0D6EFD";
}