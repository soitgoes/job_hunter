using JobHunter.Core.Providers;
using Xunit;

namespace JobHunter.Tests.Providers;

public class ZipRecruiterJobProviderTests
{
    [Fact]
    public void Provider_HasCorrectName()
    {
        var provider = new ZipRecruiterJobProvider();
        Assert.Equal("ZipRecruiter", provider.Name);
    }

    [Fact]
    public async Task SearchAsync_ThrowsNotImplemented()
    {
        var provider = new ZipRecruiterJobProvider();
        await Assert.ThrowsAsync<NotImplementedException>(() => provider.SearchAsync("test"));
    }
}
