using SmeErp.Domain.Common;

namespace SmeErp.Domain.Entities;

public class QuotationLine : BaseEntity
{
    public int QuotationId { get; set; }
    public Quotation Quotation { get; set; } = null!;
    public int ProductId { get; set; }
    public Product Product { get; set; } = null!;
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal DiscountPercent { get; set; }
    public decimal GstPercent { get; set; }
    public decimal TaxAmount { get; set; }
    /// <summary>Line total incl. tax (spec: TotalAmount; was LineTotal).</summary>
    public decimal TotalAmount { get; set; }
}