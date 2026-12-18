using QuestPDF.Infrastructure;
using SmeErp.Application.Abstractions.Identity;
using SmeErp.Application.Abstractions.Persistence;
using SmeErp.Application.Common;
using SmeErp.Application.Quotations;
using Microsoft.EntityFrameworkCore;

namespace SmeErp.Infrastructure.Pdf;

public class QuotationPdfService : IQuotationPdfService
{
    static QuotationPdfService()
    {
        QuestPDF.Settings.License = LicenseType.Community;
    }

    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;
    private readonly IQuotationService _quotationService;

    public QuotationPdfService(
        IApplicationDbContext context,
        ICurrentUserService currentUser,
        IQuotationService quotationService)
    {
        _context = context;
        _currentUser = currentUser;
        _quotationService = quotationService;
    }

    public async Task<ServiceResult<QuotationPdfFile>> GenerateAsync(
        int quotationId,
        CancellationToken cancellationToken = default)
    {
        if (!_currentUser.CompanyId.HasValue)
        {
            return ServiceResult<QuotationPdfFile>.Failure("Company context is not available.");
        }

        var companyId = _currentUser.CompanyId.Value;

        var existsForTenant = await _context.Quotations.AsNoTracking()
            .AnyAsync(q => q.Id == quotationId, cancellationToken);
        if (!existsForTenant)
        {
            return ServiceResult<QuotationPdfFile>.Failure("Quotation not found.");
        }

        var detailResult = await _quotationService.GetDetailAsync(quotationId, cancellationToken);
        if (!detailResult.Succeeded || detailResult.Value is null)
        {
            return ServiceResult<QuotationPdfFile>.Failure(detailResult.Errors.ToArray());
        }

        var settings = await _context.CompanySettings.AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == companyId, cancellationToken);
        if (settings is null)
        {
            return ServiceResult<QuotationPdfFile>.Failure("Company settings not found for your organization.");
        }

        var pdfBytes = QuotationPdfBuilder.Build(settings, detailResult.Value);
        var fileName = SanitizeFileName($"{detailResult.Value.QuotationNumber}.pdf");

        return ServiceResult<QuotationPdfFile>.Success(new QuotationPdfFile(pdfBytes, fileName));
    }

    private static string SanitizeFileName(string name)
    {
        foreach (var c in Path.GetInvalidFileNameChars())
        {
            name = name.Replace(c, '-');
        }

        return name;
    }
}