using SmeErp.Application.Common;

namespace SmeErp.Application.Catalog.Products;

public interface IProductService
{
    Task<ServiceResult<ProductListResultDto>> GetListAsync(string? search, int page, int pageSize, CancellationToken cancellationToken = default);

    Task<ServiceResult<ProductDetailDto>> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<ServiceResult<int>> CreateAsync(ProductUpsertDto model, CancellationToken cancellationToken = default);

    Task<ServiceResult> UpdateAsync(int id, ProductUpsertDto model, CancellationToken cancellationToken = default);
}