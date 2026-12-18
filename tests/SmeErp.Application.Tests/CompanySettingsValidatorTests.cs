using SmeErp.Application.Settings;
using Xunit;

namespace SmeErp.Application.Tests;

public class CompanySettingsValidatorTests
{
    [Fact]
    public void Defaults_factory_uses_expected_primary_color()
    {
        var defaults = CompanySettingsDefaults.Create();

        Assert.Equal("#0D6EFD", defaults.PrimaryColorHex);
        Assert.Equal("SME Corp Pvt Ltd", defaults.CompanyName);
        Assert.Equal(string.Empty, defaults.DefaultQuotationTerms);
    }

    [Fact]
    public void ValidateUpdate_rejects_invalid_gstin_and_accepts_normalized_pan()
    {
        var model = new CompanySettingsUpdateDto
        {
            CompanyName = "Demo Co",
            Gstin = "SHORT",
            Pan = "abcde1234f",
            PrimaryColorHex = "#0D6EFD",
        };

        model = CompanySettingsNormalizer.Normalize(model);
        var result = CompanySettingsValidator.ValidateUpdate(model);

        Assert.False(result.Succeeded);
        Assert.Contains(result.Errors, e => e.Contains("GSTIN", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public void Normalize_uppercases_gstin_pan_and_hex()
    {
        var model = new CompanySettingsUpdateDto
        {
            CompanyName = " Demo ",
            Gstin = "29abcde1234f1z5",
            Pan = "abcde1234f",
            PrimaryColorHex = "0d6efd",
        };

        model = CompanySettingsNormalizer.Normalize(model);

        Assert.Equal("Demo", model.CompanyName);
        Assert.Equal("29ABCDE1234F1Z5", model.Gstin);
        Assert.Equal("ABCDE1234F", model.Pan);
        Assert.Equal("#0D6EFD", model.PrimaryColorHex);
    }
}