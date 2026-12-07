using SmeErp.Application.Common;
using Xunit;

namespace SmeErp.Application.Tests;

public class PlaceholderTests
{
    [Fact]
    public void ServiceResult_Success_HasNoErrors()
    {
        var result = ServiceResult<string>.Success("ok");
        Assert.True(result.Succeeded);
        Assert.Equal("ok", result.Value);
        Assert.Empty(result.Errors);
    }
}