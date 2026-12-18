using SmeErp.Application.Common;

namespace SmeErp.Application.Search;

public interface ISearchService
{
    Task<ServiceResult<SearchResultsDto>> SearchAsync(string? query, CancellationToken cancellationToken = default);
}