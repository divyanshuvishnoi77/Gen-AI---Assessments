namespace SmeErp.Domain.Entities;

/// <summary>
/// Singleton application settings (expected row Id = 1 for the demo company).
/// </summary>
public class CompanySettings
{
    public int Id { get; set; }
    public string CompanyName { get; set; } = "SME Corp Pvt Ltd";
    public string? Tagline { get; set; }
    public string? AddressLine1 { get; set; }
    public string? AddressLine2 { get; set; }
    public string? City { get; set; }
    public string? State { get; set; }
    public string? PostalCode { get; set; }
    public string? Country { get; set; }
    public string? Gstin { get; set; }
    public string? Pan { get; set; }
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public string? Website { get; set; }
    public string DefaultQuotationTerms { get; set; } =
        "Prices valid for 15 days. Payment due within 30 days of acceptance.";
    public string? FooterText { get; set; }
    public string PrimaryColorHex { get; set; } = "#0d6efd";
    public decimal DefaultTaxPercent { get; set; } = 18m;
}