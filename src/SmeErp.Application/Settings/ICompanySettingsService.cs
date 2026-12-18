using SmeErp.Application.Common;

namespace SmeErp.Application.Settings;

public interface ICompanySettingsService
{
    Task<ServiceResult<CompanySettingsDto>> GetAsync(CancellationToken cancellationToken = default);

    Task<ServiceResult<CompanySettingsDto>> UpdateAsync(
        CompanySettingsUpdateDto model,
        CancellationToken cancellationToken = default);
}