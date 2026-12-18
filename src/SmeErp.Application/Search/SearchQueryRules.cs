namespace SmeErp.Application.Search;

public static class SearchQueryRules
{
    public const int MinimumQueryLength = 2;
    public const int MaxResultsPerGroup = 10;

    public static string? NormalizeQuery(string? query)
    {
        if (string.IsNullOrWhiteSpace(query))
        {
            return null;
        }

        return query.Trim();
    }

    public static bool IsQueryTooShort(string? normalizedQuery) =>
        string.IsNullOrEmpty(normalizedQuery) || normalizedQuery.Length < MinimumQueryLength;
}