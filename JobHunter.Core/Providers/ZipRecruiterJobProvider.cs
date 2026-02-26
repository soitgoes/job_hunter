using JobHunter.Core.Models;

namespace JobHunter.Core.Providers;

public class ZipRecruiterJobProvider : IJobProvider
{
    public string Name => "ZipRecruiter";

    public Task<IReadOnlyList<Job>> SearchAsync(string query, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException("ZipRecruiter provider is not implemented.");
    }

    public Task BookmarkAsync(Job job, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException("ZipRecruiter provider is not implemented.");
    }

    public Task ApplyAsync(Job job, UserProfile profile, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException("ZipRecruiter provider is not implemented.");
    }
}
