namespace SmeErp.Web.Models.Dashboard;

public class DashboardIndexViewModel
{
    public string? ErrorMessage { get; set; }

    public int TotalProducts { get; set; }

    public int TotalActiveCustomers { get; set; }

    public int QuotationsToday { get; set; }

    public decimal QuotationValueThisMonth { get; set; }
}