using JobHunter.Core.Providers;
using Xunit;

namespace JobHunter.Tests.Providers;

public class IndeedJobProviderTests
{
    [Fact]
    public void Provider_HasCorrectName()
    {
        var provider = new IndeedJobProvider();
        Assert.Equal("Indeed", provider.Name);
    }

    [Fact]
    public async Task SearchAsync_ThrowsNotImplemented()
    {
        var provider = new IndeedJobProvider();
        await Assert.ThrowsAsync<NotImplementedException>(() => provider.SearchAsync("test"));
    }
}
