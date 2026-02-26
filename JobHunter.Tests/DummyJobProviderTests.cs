using JobHunter.Core.Providers;
using Xunit;

namespace JobHunter.Tests;

public class DummyJobProviderTests
{
    [Fact]
    public async Task SearchAsync_ReturnsStaticJobs()
    {
        var provider = new DummyJobProvider();
        var results = await provider.SearchAsync("engineer");
        Assert.NotNull(results);
        Assert.True(results.Count >= 3);
        Assert.Contains(results, j => j.Title == "Senior Software Engineer");
        Assert.Contains(results, j => j.Source == "Dummy");
    }

    [Fact]
    public async Task BookmarkAsync_CompletesWithoutException()
    {
        var provider = new DummyJobProvider();
        var jobs = await provider.SearchAsync("test");
        var job = jobs[0];
        await provider.BookmarkAsync(job);
    }

    [Fact]
    public async Task ApplyAsync_CompletesWithoutException()
    {
        var provider = new DummyJobProvider();
        var jobs = await provider.SearchAsync("test");
        var job = jobs[0];
        var profile = new JobHunter.Core.Models.UserProfile { Name = "Test", Email = "test@test.com" };
        await provider.ApplyAsync(job, profile);
    }
}
