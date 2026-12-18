using SmeErp.Application.Common;

namespace SmeErp.Application.Quotations;

public interface IQuotationService
{
    Task<ServiceResult<QuotationListResultDto>> GetListAsync(int page, int pageSize, CancellationToken cancellationToken = default);

    Task<ServiceResult<QuotationDetailDto>> GetDetailAsync(int id, CancellationToken cancellationToken = default);

    Task<ServiceResult<int>> CreateAsync(QuotationCreateDto model, CancellationToken cancellationToken = default);
}