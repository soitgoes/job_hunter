using JobHunter.Core.Models;

namespace JobHunter.Core;

public interface IJobProvider
{
    string Name { get; }
    Task<IReadOnlyList<Job>> SearchAsync(string query, CancellationToken cancellationToken = default);
    Task BookmarkAsync(Job job, CancellationToken cancellationToken = default);
    Task ApplyAsync(Job job, UserProfile profile, CancellationToken cancellationToken = default);
}
