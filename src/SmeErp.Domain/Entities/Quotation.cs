using SmeErp.Domain.Common;

namespace SmeErp.Domain.Entities;

public class Quotation : BaseEntity
{
    public int CompanyId { get; set; }
    public string QuotationNumber { get; set; } = string.Empty;
    public int CustomerId { get; set; }
    public Customer Customer { get; set; } = null!;
    /// <summary>Spec: QuotationDate (stored UTC).</summary>
    public DateTime QuotationDateUtc { get; set; }
    public DateTime? ValidUntilUtc { get; set; }
    public QuotationStatus Status { get; set; } = QuotationStatus.Draft;
    /// <summary>Sum of line taxable amounts (spec: SubTotal).</summary>
    public decimal Subtotal { get; set; }
    /// <summary>Sum of line discount amounts.</summary>
    public decimal DiscountAmount { get; set; }
    public decimal TaxAmount { get; set; }
    /// <summary>Subtotal + TaxAmount (spec: TotalAmount).</summary>
    public decimal TotalAmount { get; set; }
    public string? Notes { get; set; }
    public ICollection<QuotationLine> Lines { get; set; } = new List<QuotationLine>();
}