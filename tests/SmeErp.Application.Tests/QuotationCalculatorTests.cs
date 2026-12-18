using SmeErp.Application.Quotations;
using Xunit;

namespace SmeErp.Application.Tests;

public class QuotationCalculatorTests
{
    [Fact]
    public void QuotationCalculation_two_lines_discount_before_gst_matches_header_totals()
    {
        var line1 = QuotationCalculator.CalculateLine(quantity: 2, unitPrice: 100.00m, discountPercent: 10m, gstPercent: 18m);
        Assert.Equal(200.00m, line1.GrossAmount);
        Assert.Equal(20.00m, line1.DiscountAmount);
        Assert.Equal(180.00m, line1.TaxableAmount);
        Assert.Equal(32.40m, line1.TaxAmount);
        Assert.Equal(212.40m, line1.TotalAmount);

        var line2 = QuotationCalculator.CalculateLine(quantity: 1, unitPrice: 50.00m, discountPercent: 0m, gstPercent: 12m);
        Assert.Equal(50.00m, line2.GrossAmount);
        Assert.Equal(0.00m, line2.DiscountAmount);
        Assert.Equal(50.00m, line2.TaxableAmount);
        Assert.Equal(6.00m, line2.TaxAmount);
        Assert.Equal(56.00m, line2.TotalAmount);

        var header = QuotationCalculator.CalculateHeader(new[] { line1, line2 });

        Assert.Equal(20.00m, header.DiscountAmount);
        Assert.Equal(230.00m, header.Subtotal);
        Assert.Equal(38.40m, header.TaxAmount);
        Assert.Equal(268.40m, header.TotalAmount);
    }

    [Fact]
    public void QuotationCalculation_rounding_edge_qty_three_unit_33_33_gst_18_away_from_zero()
    {
        var line = QuotationCalculator.CalculateLine(quantity: 3, unitPrice: 33.33m, discountPercent: 0m, gstPercent: 18m);

        Assert.Equal(99.99m, line.GrossAmount);
        Assert.Equal(0.00m, line.DiscountAmount);
        Assert.Equal(99.99m, line.TaxableAmount);
        Assert.Equal(18.00m, line.TaxAmount);
        Assert.Equal(117.99m, line.TotalAmount);
    }
}