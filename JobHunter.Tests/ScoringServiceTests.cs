using JobHunter.Core.Models;
using JobHunter.Core.Services;
using Xunit;

namespace JobHunter.Tests;

public class ScoringServiceTests
{
    private readonly ScoringService _sut = new();

    [Fact]
    public void Score_WhenNoProfile_ReturnsZero()
    {
        var job = new Job { Features = new[] { "Remote", "C#" } };
        var score = _sut.Score(job, null);
        Assert.Equal(0, score);
    }

    [Fact]
    public void Score_WhenJobMatchesMustHaves_ReturnsPoints()
    {
        var job = new Job { Features = new[] { "Remote", "C#" } };
        var profile = new UserProfile { MustHaves = new List<string> { "C#" }, NiceToHaves = new List<string> { "Remote" } };
        var score = _sut.Score(job, profile);
        Assert.True(score > 0);
    }

    [Fact]
    public void Score_WhenJobMissingMustHave_ReturnsZero()
    {
        var job = new Job { Features = new[] { "Remote" } };
        var profile = new UserProfile { MustHaves = new List<string> { "C#" } };
        var score = _sut.Score(job, profile);
        Assert.Equal(0, score);
    }

    [Fact]
    public void Score_OrdersByDescending_WhenMultipleJobs()
    {
        var profile = new UserProfile { MustHaves = new List<string> { "C#" }, NiceToHaves = new List<string> { "Remote", "Azure" } };
        var jobLow = new Job { Features = new[] { "C#" } };
        var jobHigh = new Job { Features = new[] { "C#", "Remote", "Azure" } };
        var scoreLow = _sut.Score(jobLow, profile);
        var scoreHigh = _sut.Score(jobHigh, profile);
        Assert.True(scoreHigh > scoreLow);
    }
}
