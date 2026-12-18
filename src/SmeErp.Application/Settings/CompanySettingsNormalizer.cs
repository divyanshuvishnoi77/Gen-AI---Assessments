using System.Globalization;

namespace SmeErp.Application.Settings;

public static class CompanySettingsNormalizer
{
    public static CompanySettingsUpdateDto Normalize(CompanySettingsUpdateDto input)
    {
        input.CompanyName = input.CompanyName?.Trim() ?? string.Empty;
        input.Tagline = TrimOrNull(input.Tagline);
        input.AddressLine1 = TrimOrNull(input.AddressLine1);
        input.AddressLine2 = TrimOrNull(input.AddressLine2);
        input.City = TrimOrNull(input.City);
        input.State = TrimOrNull(input.State);
        input.PostalCode = TrimOrNull(input.PostalCode);
        input.Country = TrimOrNull(input.Country);
        input.Gstin = ToUpperOrNull(input.Gstin);
        input.Pan = ToUpperOrNull(input.Pan);
        input.Phone = TrimOrNull(input.Phone);
        input.Email = TrimOrNull(input.Email)?.ToLowerInvariant();
        input.Website = TrimOrNull(input.Website);
        input.DefaultQuotationTerms = input.DefaultQuotationTerms?.Trim() ?? string.Empty;
        input.FooterText = TrimOrNull(input.FooterText);
        input.PrimaryColorHex = NormalizePrimaryColorHex(input.PrimaryColorHex);

        return input;
    }

    public static string? NormalizePrimaryColorHex(string? hex)
    {
        if (string.IsNullOrWhiteSpace(hex))
        {
            return null;
        }

        var value = hex.Trim();
        if (!value.StartsWith("#", StringComparison.Ordinal))
        {
            value = "#" + value;
        }

        return value.ToUpperInvariant();
    }

    private static string? TrimOrNull(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    private static string? ToUpperOrNull(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim().ToUpper(CultureInfo.InvariantCulture);
}