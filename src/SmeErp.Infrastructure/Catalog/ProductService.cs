using Microsoft.EntityFrameworkCore;
using SmeErp.Application.Abstractions.Identity;
using SmeErp.Application.Abstractions.Persistence;
using SmeErp.Application.Catalog.Products;
using SmeErp.Application.Common;
using SmeErp.Domain.Entities;

namespace SmeErp.Infrastructure.Catalog;

public class ProductService : IProductService
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;

    public ProductService(IApplicationDbContext context, ICurrentUserService currentUser)
    {
        _context = context;
        _currentUser = currentUser;
    }

    public async Task<ServiceResult<ProductListResultDto>> GetListAsync(
        string? search,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        if (!_currentUser.CompanyId.HasValue)
        {
            return ServiceResult<ProductListResultDto>.Failure("Company context is not available.");
        }

        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 5, 100);

        var query = _context.Products.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(p =>
                p.Name.Contains(term) ||
                p.Sku.Contains(term) ||
                (p.Barcode != null && p.Barcode.Contains(term)));
        }

        var total = await query.CountAsync(cancellationToken);
        var items = await query
            .OrderBy(p => p.Name)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(p => new ProductListItemDto(
                p.Id,
                p.Sku,
                p.Barcode,
                p.Name,
                p.UnitPrice,
                p.QuantityOnHand,
                p.GstPercent,
                p.IsActive))
            .ToListAsync(cancellationToken);

        return ServiceResult<ProductListResultDto>.Success(new ProductListResultDto
        {
            Items = items,
            Page = page,
            PageSize = pageSize,
            TotalCount = total,
            Search = search,
        });
    }

    public async Task<ServiceResult<ProductDetailDto>> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var product = await _context.Products.AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);

        if (product is null)
        {
            return ServiceResult<ProductDetailDto>.Failure("Product not found.");
        }

        return ServiceResult<ProductDetailDto>.Success(new ProductDetailDto(
            product.Id,
            product.Sku,
            product.Barcode,
            product.Name,
            product.Description,
            product.UnitPrice,
            product.QuantityOnHand,
            product.GstPercent,
            product.IsActive));
    }

    public async Task<ServiceResult<int>> CreateAsync(ProductUpsertDto model, CancellationToken cancellationToken = default)
    {
        var validation = await ValidateUpsertAsync(null, model, cancellationToken);
        if (!validation.Succeeded)
        {
            return ServiceResult<int>.Failure(validation.Errors.ToArray());
        }

        var companyId = _currentUser.CompanyId!.Value;
        var product = new Product
        {
            CompanyId = companyId,
            Sku = model.Sku.Trim(),
            Barcode = string.IsNullOrWhiteSpace(model.Barcode) ? null : model.Barcode.Trim(),
            Name = model.Name.Trim(),
            Description = string.IsNullOrWhiteSpace(model.Description) ? null : model.Description.Trim(),
            UnitPrice = model.UnitPrice,
            QuantityOnHand = model.QuantityOnHand,
            GstPercent = model.GstPercent,
            IsActive = model.IsActive,
            CreatedAtUtc = DateTime.UtcNow,
        };

        _context.Products.Add(product);
        await _context.SaveChangesAsync(cancellationToken);
        return ServiceResult<int>.Success(product.Id);
    }

    public async Task<ServiceResult> UpdateAsync(int id, ProductUpsertDto model, CancellationToken cancellationToken = default)
    {
        var product = await _context.Products.FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
        if (product is null)
        {
            return ServiceResult.Failure("Product not found.");
        }

        var validation = await ValidateUpsertAsync(id, model, cancellationToken);
        if (!validation.Succeeded)
        {
            return ServiceResult.Failure(validation.Errors.ToArray());
        }

        product.Sku = model.Sku.Trim();
        product.Barcode = string.IsNullOrWhiteSpace(model.Barcode) ? null : model.Barcode.Trim();
        product.Name = model.Name.Trim();
        product.Description = string.IsNullOrWhiteSpace(model.Description) ? null : model.Description.Trim();
        product.UnitPrice = model.UnitPrice;
        product.QuantityOnHand = model.QuantityOnHand;
        product.GstPercent = model.GstPercent;
        product.IsActive = model.IsActive;

        await _context.SaveChangesAsync(cancellationToken);
        return ServiceResult.Success();
    }

    private async Task<ServiceResult> ValidateUpsertAsync(int? id, ProductUpsertDto model, CancellationToken cancellationToken)
    {
        var errors = new List<string>();

        if (!_currentUser.CompanyId.HasValue)
        {
            errors.Add("Company context is not available.");
        }

        if (string.IsNullOrWhiteSpace(model.Sku))
        {
            errors.Add("SKU is required.");
        }

        if (string.IsNullOrWhiteSpace(model.Name))
        {
            errors.Add("Name is required.");
        }

        if (model.UnitPrice < 0)
        {
            errors.Add("Unit price cannot be negative.");
        }

        if (model.QuantityOnHand < 0)
        {
            errors.Add("Stock quantity cannot be negative.");
        }

        if (model.GstPercent is < 0 or > 100)
        {
            errors.Add("GST % must be between 0 and 100.");
        }

        if (errors.Count > 0)
        {
            return ServiceResult.Failure(errors.ToArray());
        }

        var skuExists = await _context.Products.AnyAsync(
            p => p.Sku == model.Sku.Trim() && (!id.HasValue || p.Id != id.Value),
            cancellationToken);
        if (skuExists)
        {
            return ServiceResult.Failure("A product with this SKU already exists.");
        }

        if (!string.IsNullOrWhiteSpace(model.Barcode))
        {
            var barcode = model.Barcode.Trim();
            var barcodeExists = await _context.Products.AnyAsync(
                p => p.Barcode == barcode && (!id.HasValue || p.Id != id.Value),
                cancellationToken);
            if (barcodeExists)
            {
                return ServiceResult.Failure("A product with this barcode already exists.");
            }
        }

        return ServiceResult.Success();
    }
}