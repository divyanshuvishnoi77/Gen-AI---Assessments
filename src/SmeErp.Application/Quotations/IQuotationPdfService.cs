using SmeErp.Application.Common;

namespace SmeErp.Application.Quotations;

public sealed record QuotationPdfFile(byte[] Content, string FileName);

public interface IQuotationPdfService
{
    Task<ServiceResult<QuotationPdfFile>> GenerateAsync(int quotationId, CancellationToken cancellationToken = default);
}