using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using SmeErp.Application.Quotations;
using SmeErp.Domain.Entities;

namespace SmeErp.Infrastructure.Pdf;

public static class QuotationPdfBuilder
{
    private static readonly string DefaultAccent = Colors.Blue.Medium;

    public static byte[] Build(CompanySettings settings, QuotationDetailDto quotation)
    {
        var accent = ParseHexColor(settings.PrimaryColorHex, DefaultAccent);

        var document = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(40);
                page.DefaultTextStyle(x => x.FontSize(10));

                page.Header().Element(c => RenderHeader(c, settings, quotation, accent));
                page.Content().Element(c => RenderContent(c, settings, quotation, accent));
                page.Footer().AlignCenter().Column(footer =>
                {
                    if (!string.IsNullOrWhiteSpace(settings.FooterText))
                    {
                        footer.Item().Text(settings.FooterText).FontSize(8).FontColor(Colors.Grey.Medium);
                    }
                    else if (!string.IsNullOrWhiteSpace(settings.CompanyName))
                    {
                        footer.Item().Text(settings.CompanyName).FontSize(8).FontColor(Colors.Grey.Medium);
                    }

                    footer.Item().Text(text =>
                    {
                        text.Span("Page ").FontSize(8);
                        text.CurrentPageNumber().FontSize(8);
                        text.Span(" of ").FontSize(8);
                        text.TotalPages().FontSize(8);
                    });
                });
            });
        });

        return document.GeneratePdf();
    }

    private static void RenderHeader(
        IContainer container,
        CompanySettings settings,
        QuotationDetailDto quotation,
        string accent)
    {
        container.Column(column =>
        {
            column.Item().Background(accent).Padding(12).Row(row =>
            {
                row.RelativeItem().Column(col =>
                {
                    col.Item().Text(settings.CompanyName).FontSize(16).Bold().FontColor(Colors.White);
                    if (!string.IsNullOrWhiteSpace(settings.Tagline))
                    {
                        col.Item().Text(settings.Tagline).FontSize(10).FontColor(Colors.White);
                    }

                    col.Item().Text("Quotation").FontSize(11).FontColor(Colors.White);
                });
                row.ConstantItem(180).AlignRight().Column(col =>
                {
                    col.Item().Text(quotation.QuotationNumber).FontSize(14).Bold().FontColor(Colors.White);
                    col.Item().Text($"Date: {quotation.QuotationDateUtc:dd MMM yyyy}").FontColor(Colors.White);
                    if (quotation.ValidUntilUtc.HasValue)
                    {
                        col.Item().Text($"Valid until: {quotation.ValidUntilUtc:dd MMM yyyy}").FontColor(Colors.White);
                    }
                });
            });

            column.Item().PaddingTop(12).Row(row =>
            {
                row.RelativeItem().Column(col =>
                {
                    col.Item().Text("From").SemiBold();
                    col.Item().Text(settings.CompanyName);
                    foreach (var line in FormatAddress(settings))
                    {
                        col.Item().Text(line);
                    }

                    if (!string.IsNullOrWhiteSpace(settings.Gstin))
                    {
                        col.Item().Text($"GSTIN: {settings.Gstin}");
                    }

                    if (!string.IsNullOrWhiteSpace(settings.Pan))
                    {
                        col.Item().Text($"PAN: {settings.Pan}");
                    }

                    if (!string.IsNullOrWhiteSpace(settings.Phone))
                    {
                        col.Item().Text($"Phone: {settings.Phone}");
                    }

                    if (!string.IsNullOrWhiteSpace(settings.Email))
                    {
                        col.Item().Text($"Email: {settings.Email}");
                    }
                });

                row.RelativeItem().Column(col =>
                {
                    col.Item().Text("Bill to").SemiBold();
                    col.Item().Text(quotation.CustomerName);
                    if (!string.IsNullOrWhiteSpace(quotation.CustomerBillingAddress))
                    {
                        col.Item().Text(quotation.CustomerBillingAddress);
                    }

                    if (!string.IsNullOrWhiteSpace(quotation.CustomerGstin))
                    {
                        col.Item().Text($"GSTIN: {quotation.CustomerGstin}");
                    }
                });
            });
        });
    }

    private static void RenderContent(
        IContainer container,
        CompanySettings settings,
        QuotationDetailDto quotation,
        string accent)
    {
        container.PaddingTop(16).Column(column =>
        {
            column.Item().Table(table =>
            {
                table.ColumnsDefinition(columns =>
                {
                    columns.RelativeColumn(3);
                    columns.ConstantColumn(40);
                    columns.ConstantColumn(60);
                    columns.ConstantColumn(50);
                    columns.ConstantColumn(45);
                    columns.ConstantColumn(55);
                    columns.ConstantColumn(65);
                });

                table.Header(header =>
                {
                    header.Cell().Background(accent).Padding(4).Text("Product").FontColor(Colors.White).SemiBold();
                    header.Cell().Background(accent).Padding(4).AlignRight().Text("Qty").FontColor(Colors.White).SemiBold();
                    header.Cell().Background(accent).Padding(4).AlignRight().Text("Price").FontColor(Colors.White).SemiBold();
                    header.Cell().Background(accent).Padding(4).AlignRight().Text("Disc%").FontColor(Colors.White).SemiBold();
                    header.Cell().Background(accent).Padding(4).AlignRight().Text("GST%").FontColor(Colors.White).SemiBold();
                    header.Cell().Background(accent).Padding(4).AlignRight().Text("Tax").FontColor(Colors.White).SemiBold();
                    header.Cell().Background(accent).Padding(4).AlignRight().Text("Total").FontColor(Colors.White).SemiBold();
                });

                foreach (var line in quotation.Lines)
                {
                    table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(4)
                        .Text($"{line.Sku} — {line.ProductName}");
                    table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(4).AlignRight()
                        .Text(line.Quantity.ToString());
                    table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(4).AlignRight()
                        .Text(line.UnitPrice.ToString("N2"));
                    table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(4).AlignRight()
                        .Text(line.DiscountPercent.ToString("N2"));
                    table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(4).AlignRight()
                        .Text(line.GstPercent.ToString("N2"));
                    table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(4).AlignRight()
                        .Text(line.TaxAmount.ToString("N2"));
                    table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(4).AlignRight()
                        .Text(line.TotalAmount.ToString("N2"));
                }
            });

            column.Item().PaddingTop(12).AlignRight().Width(220).Background(Colors.Grey.Lighten4).Border(1)
                .BorderColor(accent).Padding(8).Column(totals =>
                {
                    totals.Item().Row(r =>
                    {
                        r.RelativeItem().Text("Subtotal");
                        r.ConstantItem(80).AlignRight().Text(quotation.Subtotal.ToString("N2"));
                    });
                    totals.Item().Row(r =>
                    {
                        r.RelativeItem().Text("Total discount");
                        r.ConstantItem(80).AlignRight().Text(quotation.DiscountAmount.ToString("N2"));
                    });
                    totals.Item().Row(r =>
                    {
                        r.RelativeItem().Text("Tax");
                        r.ConstantItem(80).AlignRight().Text(quotation.TaxAmount.ToString("N2"));
                    });
                    totals.Item().LineHorizontal(1).LineColor(accent);
                    totals.Item().Row(r =>
                    {
                        r.RelativeItem().Text("Grand total").SemiBold();
                        r.ConstantItem(80).AlignRight().Text(quotation.TotalAmount.ToString("N2")).SemiBold();
                    });
                });

            if (!string.IsNullOrWhiteSpace(quotation.Notes))
            {
                column.Item().PaddingTop(12).Column(notes =>
                {
                    notes.Item().Text("Notes").SemiBold();
                    notes.Item().Text(quotation.Notes);
                });
            }

            if (!string.IsNullOrWhiteSpace(settings.DefaultQuotationTerms))
            {
                column.Item().PaddingTop(12).Column(terms =>
                {
                    terms.Item().Text("Terms & conditions").SemiBold();
                    terms.Item().Text(settings.DefaultQuotationTerms);
                });
            }
        });
    }

    private static IEnumerable<string> FormatAddress(CompanySettings settings)
    {
        if (!string.IsNullOrWhiteSpace(settings.AddressLine1))
        {
            yield return settings.AddressLine1;
        }

        if (!string.IsNullOrWhiteSpace(settings.AddressLine2))
        {
            yield return settings.AddressLine2;
        }

        var cityLine = string.Join(", ",
            new[] { settings.City, settings.State, settings.PostalCode }.Where(s => !string.IsNullOrWhiteSpace(s)));
        if (!string.IsNullOrWhiteSpace(cityLine))
        {
            yield return cityLine;
        }

        if (!string.IsNullOrWhiteSpace(settings.Country))
        {
            yield return settings.Country;
        }
    }

    internal static string ParseHexColor(string? hex, string fallback)
    {
        if (string.IsNullOrWhiteSpace(hex))
        {
            return fallback;
        }

        var value = hex.Trim();
        if (!value.StartsWith("#", StringComparison.Ordinal))
        {
            value = "#" + value;
        }

        var digits = value.TrimStart(new[] { '#' });
        if (digits.Length != 6)
        {
            return fallback;
        }

        return int.TryParse(digits, System.Globalization.NumberStyles.HexNumber, null, out _)
            ? value
            : fallback;
    }
}