using SmeErp.Domain.Common;

namespace SmeErp.Domain.Entities;

public class Quotation : BaseEntity
{
    public int CompanyId { get; set; }
    public string QuotationNumber { get; set; } = string.Empty;
    public int CustomerId { get; set; }
    public Customer Customer { get; set; } = null!;
    public DateTime QuotationDateUtc { get; set; }
    public QuotationStatus Status { get; set; } = QuotationStatus.Draft;
    public decimal Subtotal { get; set; }
    public decimal TaxPercent { get; set; }
    public decimal TaxAmount { get; set; }
    public decimal Total { get; set; }
    public string? Notes { get; set; }
    public ICollection<QuotationLine> Lines { get; set; } = new List<QuotationLine>();
}