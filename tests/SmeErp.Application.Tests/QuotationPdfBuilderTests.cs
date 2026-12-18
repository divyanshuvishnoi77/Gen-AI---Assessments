using QuestPDF.Infrastructure;
using SmeErp.Application.Quotations;
using SmeErp.Domain.Entities;
using SmeErp.Infrastructure.Pdf;
using Xunit;

namespace SmeErp.Application.Tests;

public class QuotationPdfBuilderTests
{
    static QuotationPdfBuilderTests()
    {
        QuestPDF.Settings.License = LicenseType.Community;
    }

    [Fact]
    public void Build_produces_non_empty_pdf_bytes()
    {
        var settings = new CompanySettings
        {
            Id = 1,
            CompanyName = "Acme Demo Pvt Ltd",
            AddressLine1 = "12 Industrial Area",
            City = "Pune",
            State = "MH",
            PostalCode = "411001",
            Country = "India",
            Gstin = "27AAAAA0000A1Z5",
            Phone = "+91 90000 00000",
            Email = "billing@acme.test",
            DefaultQuotationTerms = "Valid 15 days. Prices exclusive of freight.",
            PrimaryColorHex = "#0d6efd",
        };

        var quotation = new QuotationDetailDto(
            Id: 1,
            QuotationNumber: "QTN-2026-0001",
            CustomerId: 1,
            CustomerName: "Beta Traders",
            CustomerBillingAddress: "Market Road, Pune",
            CustomerGstin: "27BBBBB0000B1Z5",
            QuotationDateUtc: new DateTime(2026, 12, 18, 0, 0, 0, DateTimeKind.Utc),
            ValidUntilUtc: new DateTime(2027, 1, 2, 0, 0, 0, DateTimeKind.Utc),
            Status: QuotationStatus.Draft,
            DiscountAmount: 50m,
            Subtotal: 1000m,
            TaxAmount: 171m,
            TotalAmount: 1121m,
            Notes: "Thank you for your business.",
            Lines: new[]
            {
                new QuotationLineDetailDto(1, "Widget A", "WGT-A", 2, 500m, 5m, 18m, 85.5m, 950m),
            });

        var pdf = QuotationPdfBuilder.Build(settings, quotation);

        Assert.NotNull(pdf);
        Assert.True(pdf.Length > 500);
        Assert.Equal(0x25, pdf[0]);
        Assert.Equal(0x50, pdf[1]);
        Assert.Equal(0x44, pdf[2]);
        Assert.Equal(0x46, pdf[3]);
    }
}