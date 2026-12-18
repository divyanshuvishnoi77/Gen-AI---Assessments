using SmeErp.Application.Common;

namespace SmeErp.Application.Dashboard;

public interface IDashboardService
{
    Task<ServiceResult<DashboardKpisDto>> GetKpisAsync(CancellationToken cancellationToken = default);
}