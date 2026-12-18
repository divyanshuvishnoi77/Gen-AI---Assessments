using QuestPDF.Infrastructure;
using SmeErp.Application.Quotations;
using SmeErp.Application.Settings;
using SmeErp.Domain.Entities;
using SmeErp.Infrastructure.Pdf;
using Xunit;

namespace SmeErp.Application.Tests;

public class CompanySettingsPdfContextTests
{
    static CompanySettingsPdfContextTests()
    {
        QuestPDF.Settings.License = LicenseType.Community;
    }

    [Fact]
    public void SettingsDefaults_PdfContext_parse_hex_uses_settings_colour_not_generic_fallback()
    {
        const string customHex = "#1A2B3C";
        var parsed = QuotationPdfBuilder.ParseHexColor(customHex, "#0D6EFD");
        Assert.Equal(customHex, parsed);
        Assert.NotEqual("#0D6EFD", parsed);
    }

    [Fact]
    public void SettingsDefaults_PdfContext_builds_pdf_from_defaults_customised_branding()
    {
        var dto = CompanySettingsDefaults.Create(settingsId: 42);
        Assert.Equal("#0D6EFD", dto.PrimaryColorHex);
        Assert.Equal("SME Corp Pvt Ltd", dto.CompanyName);

        var settings = new CompanySettings
        {
            Id = dto.Id,
            CompanyName = "Orbit Tools Ltd",
            Gstin = "29ORBIT0000O1Z9",
            Pan = "ORBIT1234Z",
            FooterText = "Authorized signatory not required for quotations.",
            PrimaryColorHex = "#AA5500",
            DefaultQuotationTerms = "Net 15 days from acceptance.",
            AddressLine1 = "Unit 9, Export Park",
            City = "Chennai",
            Country = "India",
        };

        var quotation = new QuotationDetailDto(
            Id: 1,
            QuotationNumber: "QTN-2026-0099",
            CustomerId: 1,
            CustomerName: "Sample Buyer",
            CustomerBillingAddress: null,
            CustomerGstin: null,
            QuotationDateUtc: DateTime.UtcNow,
            ValidUntilUtc: null,
            Status: QuotationStatus.Draft,
            DiscountAmount: 0m,
            Subtotal: 100m,
            TaxAmount: 18m,
            TotalAmount: 118m,
            Notes: null,
            Lines: new[]
            {
                new QuotationLineDetailDto(1, "Spanner", "SPN-1", 1, 100m, 0m, 18m, 18m, 118m),
            });

        var pdf = QuotationPdfBuilder.Build(settings, quotation);

        Assert.True(pdf.Length > 500);
        Assert.Equal(0x25, pdf[0]);
        Assert.Equal(0x50, pdf[1]);
        Assert.Equal(0x44, pdf[2]);
        Assert.Equal(0x46, pdf[3]);
    }

    [Fact]
    public void SettingsDefaults_validator_rejects_invalid_primary_color_hex()
    {
        var model = new CompanySettingsUpdateDto
        {
            CompanyName = "Demo Co",
            PrimaryColorHex = "#GGGGGG",
        };

        model = CompanySettingsNormalizer.Normalize(model);
        var result = CompanySettingsValidator.ValidateUpdate(model);

        Assert.False(result.Succeeded);
        Assert.Contains(result.Errors, e => e.Contains("Primary color", StringComparison.OrdinalIgnoreCase));
    }
}