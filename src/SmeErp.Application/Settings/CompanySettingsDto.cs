namespace SmeErp.Application.Settings;

public sealed record CompanySettingsDto(
    int Id,
    string CompanyName,
    string? Tagline,
    string? AddressLine1,
    string? AddressLine2,
    string? City,
    string? State,
    string? PostalCode,
    string? Country,
    string? Gstin,
    string? Pan,
    string? Phone,
    string? Email,
    string? Website,
    string DefaultQuotationTerms,
    string? FooterText,
    string PrimaryColorHex,
    decimal DefaultTaxPercent);

public sealed class CompanySettingsUpdateDto
{
    public string CompanyName { get; set; } = string.Empty;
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
    public string? DefaultQuotationTerms { get; set; }
    public string? FooterText { get; set; }
    public string? PrimaryColorHex { get; set; }
}