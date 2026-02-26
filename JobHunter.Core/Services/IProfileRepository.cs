using JobHunter.Core.Models;

namespace JobHunter.Core.Services;

public interface IProfileRepository
{
    Task<UserProfile?> GetAsync(CancellationToken cancellationToken = default);
    Task SaveAsync(UserProfile profile, CancellationToken cancellationToken = default);
    Task<bool> ExistsAsync(CancellationToken cancellationToken = default);
}
