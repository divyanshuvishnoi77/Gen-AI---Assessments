namespace SmeErp.Application.Dashboard;

public sealed record DashboardKpisDto(
    int TotalProducts,
    int TotalActiveCustomers,
    int QuotationsToday,
    decimal QuotationValueThisMonth);