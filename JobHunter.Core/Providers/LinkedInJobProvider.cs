using JobHunter.Core.Models;

namespace JobHunter.Core.Providers;

public class LinkedInJobProvider : IJobProvider
{
    public string Name => "LinkedIn";

    public Task<IReadOnlyList<Job>> SearchAsync(string query, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException("LinkedIn provider is not implemented.");
    }

    public Task BookmarkAsync(Job job, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException("LinkedIn provider is not implemented.");
    }

    public Task ApplyAsync(Job job, UserProfile profile, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException("LinkedIn provider is not implemented.");
    }
}
