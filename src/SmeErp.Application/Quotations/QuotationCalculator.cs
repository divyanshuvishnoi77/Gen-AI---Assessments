namespace SmeErp.Application.Quotations;

/// <summary>
/// Pure quotation math — rounding: 2 decimal places, <see cref="MidpointRounding.AwayFromZero"/> per amount.
/// </summary>
public static class QuotationCalculator
{
    public static decimal RoundMoney(decimal value) =>
        Math.Round(value, 2, MidpointRounding.AwayFromZero);

    public static QuotationLineCalculation CalculateLine(
        int quantity,
        decimal unitPrice,
        decimal discountPercent,
        decimal gstPercent)
    {
        var gross = RoundMoney(quantity * unitPrice);
        var discount = RoundMoney(gross * (discountPercent / 100m));
        var taxable = RoundMoney(gross - discount);
        var tax = RoundMoney(taxable * (gstPercent / 100m));
        var total = RoundMoney(taxable + tax);

        return new QuotationLineCalculation(gross, discount, taxable, tax, total);
    }

    public static QuotationHeaderCalculation CalculateHeader(IReadOnlyList<QuotationLineCalculation> lines)
    {
        var discountTotal = RoundMoney(lines.Sum(l => l.DiscountAmount));
        var subtotal = RoundMoney(lines.Sum(l => l.TaxableAmount));
        var taxTotal = RoundMoney(lines.Sum(l => l.TaxAmount));
        var total = RoundMoney(subtotal + taxTotal);

        return new QuotationHeaderCalculation(discountTotal, subtotal, taxTotal, total);
    }
}

public sealed record QuotationLineCalculation(
    decimal GrossAmount,
    decimal DiscountAmount,
    decimal TaxableAmount,
    decimal TaxAmount,
    decimal TotalAmount);

public sealed record QuotationHeaderCalculation(
    decimal DiscountAmount,
    decimal Subtotal,
    decimal TaxAmount,
    decimal TotalAmount);