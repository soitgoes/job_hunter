using JobHunter.Core.Models;

namespace JobHunter.Core.Providers;

public class DummyJobProvider : IJobProvider
{
    public string Name => "Dummy";

    private static readonly IReadOnlyList<Job> StaticJobs = new List<Job>
    {
        new Job
        {
            Id = "dummy-1",
            Title = "Senior Software Engineer",
            Description = "Build scalable systems with C# and .NET.",
            Features = new[] { "Remote", "C#", ".NET", "Azure", "Health insurance" },
            Url = "https://example.com/jobs/1",
            Source = "Dummy"
        },
        new Job
        {
            Id = "dummy-2",
            Title = "Full Stack Developer",
            Description = "React and Node.js experience required.",
            Features = new[] { "Hybrid", "React", "Node.js", "401k" },
            Url = "https://example.com/jobs/2",
            Source = "Dummy"
        },
        new Job
        {
            Id = "dummy-3",
            Title = "Backend Engineer",
            Description = "Work on APIs and data pipelines.",
            Features = new[] { "Remote", "Python", "SQL", "Flexible hours" },
            Url = "https://example.com/jobs/3",
            Source = "Dummy"
        }
    };

    public Task<IReadOnlyList<Job>> SearchAsync(string query, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return Task.FromResult(StaticJobs);
    }

    public Task BookmarkAsync(Job job, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return Task.CompletedTask;
    }

    public Task ApplyAsync(Job job, UserProfile profile, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return Task.CompletedTask;
    }
}
