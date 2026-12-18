using Microsoft.EntityFrameworkCore;
using SmeErp.Application.Abstractions.Identity;
using SmeErp.Application.Abstractions.Persistence;
using SmeErp.Application.Common;
using SmeErp.Application.Quotations;
using SmeErp.Domain.Entities;

namespace SmeErp.Infrastructure.Quotations;

public class QuotationService : IQuotationService
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;

    public QuotationService(IApplicationDbContext context, ICurrentUserService currentUser)
    {
        _context = context;
        _currentUser = currentUser;
    }

    public async Task<ServiceResult<QuotationListResultDto>> GetListAsync(
        int page,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        if (!_currentUser.CompanyId.HasValue)
        {
            return ServiceResult<QuotationListResultDto>.Failure("Company context is not available.");
        }

        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 5, 100);

        var query = _context.Quotations.AsNoTracking()
            .Include(q => q.Customer)
            .OrderByDescending(q => q.QuotationDateUtc)
            .ThenByDescending(q => q.Id);

        var total = await query.CountAsync(cancellationToken);
        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(q => new QuotationListItemDto(
                q.Id,
                q.QuotationNumber,
                q.Customer.Name,
                q.QuotationDateUtc,
                q.Status,
                q.TotalAmount))
            .ToListAsync(cancellationToken);

        return ServiceResult<QuotationListResultDto>.Success(new QuotationListResultDto
        {
            Items = items,
            Page = page,
            PageSize = pageSize,
            TotalCount = total,
        });
    }

    public async Task<ServiceResult<QuotationDetailDto>> GetDetailAsync(int id, CancellationToken cancellationToken = default)
    {
        var quotation = await _context.Quotations.AsNoTracking()
            .Include(q => q.Customer)
            .Include(q => q.Lines)
            .ThenInclude(l => l.Product)
            .FirstOrDefaultAsync(q => q.Id == id, cancellationToken);

        if (quotation is null)
        {
            return ServiceResult<QuotationDetailDto>.Failure("Quotation not found.");
        }

        return ServiceResult<QuotationDetailDto>.Success(MapDetail(quotation));
    }

    public async Task<ServiceResult<int>> CreateAsync(QuotationCreateDto model, CancellationToken cancellationToken = default)
    {
        if (!_currentUser.CompanyId.HasValue)
        {
            return ServiceResult<int>.Failure("Company context is not available.");
        }

        var companyId = _currentUser.CompanyId.Value;

        var customer = await _context.Customers.AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == model.CustomerId, cancellationToken);
        if (customer is null)
        {
            return ServiceResult<int>.Failure("Customer is required and must exist for your company.");
        }

        if (model.Lines is null || model.Lines.Count == 0)
        {
            return ServiceResult<int>.Failure("At least one line item is required.");
        }

        var lineCalcs = new List<QuotationLineCalculation>();
        var lineEntities = new List<QuotationLine>();

        foreach (var (input, index) in model.Lines.Select((l, i) => (l, i)))
        {
            var lineNumber = index + 1;
            if (input.ProductId <= 0)
            {
                return ServiceResult<int>.Failure($"Line {lineNumber}: product is required.");
            }

            if (input.Quantity <= 0)
            {
                return ServiceResult<int>.Failure($"Line {lineNumber}: quantity must be greater than zero.");
            }

            if (input.UnitPrice < 0)
            {
                return ServiceResult<int>.Failure($"Line {lineNumber}: unit price cannot be negative.");
            }

            if (input.DiscountPercent is < 0 or > 100)
            {
                return ServiceResult<int>.Failure($"Line {lineNumber}: discount % must be between 0 and 100.");
            }

            if (input.GstPercent is < 0 or > 100)
            {
                return ServiceResult<int>.Failure($"Line {lineNumber}: GST % must be between 0 and 100.");
            }

            var product = await _context.Products.AsNoTracking()
                .FirstOrDefaultAsync(p => p.Id == input.ProductId, cancellationToken);
            if (product is null)
            {
                return ServiceResult<int>.Failure($"Line {lineNumber}: product not found for your company.");
            }

            var calc = QuotationCalculator.CalculateLine(
                input.Quantity,
                input.UnitPrice,
                input.DiscountPercent,
                input.GstPercent);
            lineCalcs.Add(calc);

            lineEntities.Add(new QuotationLine
            {
                ProductId = product.Id,
                Quantity = input.Quantity,
                UnitPrice = input.UnitPrice,
                DiscountPercent = input.DiscountPercent,
                GstPercent = input.GstPercent,
                TaxAmount = calc.TaxAmount,
                TotalAmount = calc.TotalAmount,
            });
        }

        var header = QuotationCalculator.CalculateHeader(lineCalcs);
        var quotationDateUtc = DateTime.SpecifyKind(model.QuotationDate.Date, DateTimeKind.Utc);
        DateTime? validUntilUtc = model.ValidUntil.HasValue
            ? DateTime.SpecifyKind(model.ValidUntil.Value.Date, DateTimeKind.Utc)
            : null;

        if (validUntilUtc.HasValue && validUntilUtc < quotationDateUtc)
        {
            return ServiceResult<int>.Failure("Valid until date cannot be before quotation date.");
        }

        var year = quotationDateUtc.Year;
        var number = await AllocateQuotationNumberAsync(companyId, year, cancellationToken);

        var quotation = new Quotation
        {
            CompanyId = companyId,
            QuotationNumber = number,
            CustomerId = model.CustomerId,
            QuotationDateUtc = quotationDateUtc,
            ValidUntilUtc = validUntilUtc,
            Status = QuotationStatus.Draft,
            DiscountAmount = header.DiscountAmount,
            Subtotal = header.Subtotal,
            TaxAmount = header.TaxAmount,
            TotalAmount = header.TotalAmount,
            Notes = string.IsNullOrWhiteSpace(model.Notes) ? null : model.Notes.Trim(),
            Lines = lineEntities,
        };

        _context.Quotations.Add(quotation);
        await _context.SaveChangesAsync(cancellationToken);

        return ServiceResult<int>.Success(quotation.Id);
    }

    private async Task<string> AllocateQuotationNumberAsync(int companyId, int year, CancellationToken cancellationToken)
    {
        var prefix = $"QTN-{year}-";
        var numbers = await _context.Quotations.AsNoTracking()
            .Where(q => q.CompanyId == companyId && q.QuotationNumber.StartsWith(prefix))
            .Select(q => q.QuotationNumber)
            .ToListAsync(cancellationToken);

        var sequence = 1;
        if (numbers.Count > 0)
        {
            sequence = numbers
                .Select(n =>
                {
                    var suffix = n.Length > prefix.Length ? n[prefix.Length..] : "0";
                    return int.TryParse(suffix, out var value) ? value : 0;
                })
                .DefaultIfEmpty(0)
                .Max() + 1;
        }

        return $"{prefix}{sequence:D4}";
    }

    private static QuotationDetailDto MapDetail(Quotation quotation) =>
        new(
            quotation.Id,
            quotation.QuotationNumber,
            quotation.CustomerId,
            quotation.Customer.Name,
            quotation.Customer.BillingAddress,
            quotation.Customer.Gstin,
            quotation.QuotationDateUtc,
            quotation.ValidUntilUtc,
            quotation.Status,
            quotation.DiscountAmount,
            quotation.Subtotal,
            quotation.TaxAmount,
            quotation.TotalAmount,
            quotation.Notes,
            quotation.Lines
                .OrderBy(l => l.Id)
                .Select(l => new QuotationLineDetailDto(
                    l.ProductId,
                    l.Product.Name,
                    l.Product.Sku,
                    l.Quantity,
                    l.UnitPrice,
                    l.DiscountPercent,
                    l.GstPercent,
                    l.TaxAmount,
                    l.TotalAmount))
                .ToList());
}