using System.Net.Mail;
using System.Text.RegularExpressions;
using SmeErp.Application.Common;

namespace SmeErp.Application.Settings;

public static class CompanySettingsValidator
{
    private static readonly Regex GstinPattern = new(@"^[0-9A-Z]{15}$", RegexOptions.Compiled);
    private static readonly Regex PanPattern = new(@"^[0-9A-Z]{10}$", RegexOptions.Compiled);
    private static readonly Regex HexColorPattern = new(@"^#[0-9A-F]{6}$", RegexOptions.Compiled);

    public static ServiceResult ValidateUpdate(CompanySettingsUpdateDto model)
    {
        var errors = new List<string>();

        if (string.IsNullOrWhiteSpace(model.CompanyName))
        {
            errors.Add("Company name is required.");
        }

        if (!string.IsNullOrWhiteSpace(model.Gstin) && !GstinPattern.IsMatch(model.Gstin))
        {
            errors.Add("GSTIN must be exactly 15 uppercase letters or digits when provided.");
        }

        if (!string.IsNullOrWhiteSpace(model.Pan) && !PanPattern.IsMatch(model.Pan))
        {
            errors.Add("PAN must be exactly 10 uppercase letters or digits when provided.");
        }

        if (!string.IsNullOrWhiteSpace(model.Email) && !IsValidEmail(model.Email))
        {
            errors.Add("Email address format is invalid.");
        }

        if (string.IsNullOrWhiteSpace(model.PrimaryColorHex)
            || !HexColorPattern.IsMatch(model.PrimaryColorHex))
        {
            errors.Add("Primary color must be a #RRGGBB hex value (example: #0D6EFD).");
        }

        return errors.Count == 0
            ? ServiceResult.Success()
            : ServiceResult.Failure(errors.ToArray());
    }

    private static bool IsValidEmail(string email)
    {
        try
        {
            _ = new MailAddress(email);
            return email.Contains('@', StringComparison.Ordinal);
        }
        catch (FormatException)
        {
            return false;
        }
    }
}