using JobHunter.Core.Providers;
using Xunit;

namespace JobHunter.Tests.Providers;

public class LinkedInJobProviderTests
{
    [Fact]
    public void Provider_HasCorrectName()
    {
        var provider = new LinkedInJobProvider();
        Assert.Equal("LinkedIn", provider.Name);
    }

    [Fact]
    public async Task SearchAsync_ThrowsNotImplemented()
    {
        var provider = new LinkedInJobProvider();
        await Assert.ThrowsAsync<NotImplementedException>(() => provider.SearchAsync("test"));
    }
}
