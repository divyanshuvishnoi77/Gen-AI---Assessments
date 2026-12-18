using Microsoft.EntityFrameworkCore;
using SmeErp.Application.Abstractions.Identity;
using SmeErp.Application.Abstractions.Persistence;
using SmeErp.Application.Catalog.Customers;
using SmeErp.Application.Common;

namespace SmeErp.Infrastructure.Catalog;

public class CustomerService : ICustomerService
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;

    public CustomerService(IApplicationDbContext context, ICurrentUserService currentUser)
    {
        _context = context;
        _currentUser = currentUser;
    }

    public async Task<ServiceResult<CustomerListResultDto>> GetListAsync(
        int page,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        if (!_currentUser.CompanyId.HasValue)
        {
            return ServiceResult<CustomerListResultDto>.Failure("Company context is not available.");
        }

        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 5, 100);

        var query = _context.Customers.AsNoTracking();
        var total = await query.CountAsync(cancellationToken);
        var items = await query
            .OrderBy(c => c.Name)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(c => new CustomerListItemDto(
                c.Id,
                c.Name,
                c.Email,
                c.Phone,
                c.Gstin,
                c.IsActive))
            .ToListAsync(cancellationToken);

        return ServiceResult<CustomerListResultDto>.Success(new CustomerListResultDto
        {
            Items = items,
            Page = page,
            PageSize = pageSize,
            TotalCount = total,
        });
    }

    public async Task<ServiceResult<CustomerDetailDto>> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var customer = await _context.Customers.AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);

        if (customer is null)
        {
            return ServiceResult<CustomerDetailDto>.Failure("Customer not found.");
        }

        return ServiceResult<CustomerDetailDto>.Success(new CustomerDetailDto(
            customer.Id,
            customer.Name,
            customer.Email,
            customer.Phone,
            customer.BillingAddress,
            customer.Gstin,
            customer.IsActive));
    }

    public async Task<ServiceResult<int>> CreateAsync(CustomerUpsertDto model, CancellationToken cancellationToken = default)
    {
        var validation = ValidateUpsert(model);
        if (!validation.Succeeded)
        {
            return ServiceResult<int>.Failure(validation.Errors.ToArray());
        }

        if (!_currentUser.CompanyId.HasValue)
        {
            return ServiceResult<int>.Failure("Company context is not available.");
        }

        var customer = new Domain.Entities.Customer
        {
            CompanyId = _currentUser.CompanyId.Value,
            Name = model.Name.Trim(),
            Email = string.IsNullOrWhiteSpace(model.Email) ? null : model.Email.Trim(),
            Phone = string.IsNullOrWhiteSpace(model.Phone) ? null : model.Phone.Trim(),
            BillingAddress = string.IsNullOrWhiteSpace(model.BillingAddress) ? null : model.BillingAddress.Trim(),
            Gstin = string.IsNullOrWhiteSpace(model.Gstin) ? null : model.Gstin.Trim(),
            IsActive = model.IsActive,
            CreatedAtUtc = DateTime.UtcNow,
        };

        _context.Customers.Add(customer);
        await _context.SaveChangesAsync(cancellationToken);
        return ServiceResult<int>.Success(customer.Id);
    }

    public async Task<ServiceResult> UpdateAsync(int id, CustomerUpsertDto model, CancellationToken cancellationToken = default)
    {
        var customer = await _context.Customers.FirstOrDefaultAsync(c => c.Id == id, cancellationToken);
        if (customer is null)
        {
            return ServiceResult.Failure("Customer not found.");
        }

        var validation = ValidateUpsert(model);
        if (!validation.Succeeded)
        {
            return ServiceResult.Failure(validation.Errors.ToArray());
        }

        customer.Name = model.Name.Trim();
        customer.Email = string.IsNullOrWhiteSpace(model.Email) ? null : model.Email.Trim();
        customer.Phone = string.IsNullOrWhiteSpace(model.Phone) ? null : model.Phone.Trim();
        customer.BillingAddress = string.IsNullOrWhiteSpace(model.BillingAddress) ? null : model.BillingAddress.Trim();
        customer.Gstin = string.IsNullOrWhiteSpace(model.Gstin) ? null : model.Gstin.Trim();
        customer.IsActive = model.IsActive;

        await _context.SaveChangesAsync(cancellationToken);
        return ServiceResult.Success();
    }

    private static ServiceResult ValidateUpsert(CustomerUpsertDto model)
    {
        if (string.IsNullOrWhiteSpace(model.Name))
        {
            return ServiceResult.Failure("Customer name is required.");
        }

        return ServiceResult.Success();
    }
}