namespace SmeErp.Application.Settings;

/// <summary>
/// Default profile when no <c>CompanySettings</c> row exists (demo / first-run).
/// </summary>
public static class CompanySettingsDefaults
{
    public const string DefaultPrimaryColorHex = "#0D6EFD";

    public static CompanySettingsDto Create(int settingsId = 1) =>
        new(
            Id: settingsId,
            CompanyName: "SME Corp Pvt Ltd",
            Tagline: null,
            AddressLine1: null,
            AddressLine2: null,
            City: null,
            State: null,
            PostalCode: null,
            Country: null,
            Gstin: null,
            Pan: null,
            Phone: null,
            Email: null,
            Website: null,
            DefaultQuotationTerms: string.Empty,
            FooterText: null,
            PrimaryColorHex: DefaultPrimaryColorHex,
            DefaultTaxPercent: 18m);
}