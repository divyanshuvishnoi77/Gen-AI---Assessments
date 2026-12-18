using SmeErp.Application.Common;

namespace SmeErp.Application.Catalog.Customers;

public interface ICustomerService
{
    Task<ServiceResult<CustomerListResultDto>> GetListAsync(int page, int pageSize, CancellationToken cancellationToken = default);

    Task<ServiceResult<CustomerDetailDto>> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<ServiceResult<int>> CreateAsync(CustomerUpsertDto model, CancellationToken cancellationToken = default);

    Task<ServiceResult> UpdateAsync(int id, CustomerUpsertDto model, CancellationToken cancellationToken = default);
}