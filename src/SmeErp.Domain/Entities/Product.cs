using SmeErp.Domain.Common;

namespace SmeErp.Domain.Entities;

public class Product : BaseEntity
{
    public int CompanyId { get; set; }
    public string Sku { get; set; } = string.Empty;
    public string? Barcode { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal UnitPrice { get; set; }
    /// <summary>Current stock on hand (spec: stock / quantity on hand).</summary>
    public int QuantityOnHand { get; set; }
    public decimal GstPercent { get; set; } = 18m;
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAtUtc { get; set; }
}