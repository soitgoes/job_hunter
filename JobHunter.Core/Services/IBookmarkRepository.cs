using JobHunter.Core.Models;

namespace JobHunter.Core.Services;

public interface IBookmarkRepository
{
    Task<IReadOnlyList<Bookmark>> GetAllAsync(CancellationToken cancellationToken = default);
    Task AddAsync(Bookmark bookmark, CancellationToken cancellationToken = default);
    Task RemoveAsync(string bookmarkId, CancellationToken cancellationToken = default);
    Task<bool> ExistsByJobIdAsync(string jobId, string source, CancellationToken cancellationToken = default);
}
