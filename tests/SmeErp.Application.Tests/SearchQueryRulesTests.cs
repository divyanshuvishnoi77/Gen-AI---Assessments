using SmeErp.Application.Search;
using Xunit;

namespace SmeErp.Application.Tests;

public class SearchQueryRulesTests
{
    [Theory]
    [InlineData(null, true)]
    [InlineData("", true)]
    [InlineData(" ", true)]
    [InlineData("a", true)]
    [InlineData("ab", false)]
    [InlineData("  widget  ", false)]
    public void IsQueryTooShort_enforces_minimum_length(string? input, bool expectedTooShort)
    {
        var normalized = SearchQueryRules.NormalizeQuery(input);
        Assert.Equal(expectedTooShort, SearchQueryRules.IsQueryTooShort(normalized));
    }

    [Fact]
    public void NormalizeQuery_trims_whitespace()
    {
        Assert.Equal("ab", SearchQueryRules.NormalizeQuery("  ab "));
    }
}