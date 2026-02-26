using System.Text.Json;
using JobHunter.Core.Models;

namespace JobHunter.Core.Services;

public class BookmarkRepository : IBookmarkRepository
{
    private readonly IAppDataPath _appDataPath;
    private static readonly JsonSerializerOptions Options = new() { WriteIndented = true };

    public BookmarkRepository(IAppDataPath appDataPath)
    {
        _appDataPath = appDataPath;
    }

    private string BookmarksPath => Path.Combine(_appDataPath.Root, "bookmarks.json");

    public async Task<IReadOnlyList<Bookmark>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var path = BookmarksPath;
        if (!File.Exists(path))
            return Array.Empty<Bookmark>();
        var json = await File.ReadAllTextAsync(path, cancellationToken);
        var list = JsonSerializer.Deserialize<List<Bookmark>>(json);
        return list ?? new List<Bookmark>();
    }

    public async Task AddAsync(Bookmark bookmark, CancellationToken cancellationToken = default)
    {
        var list = (await GetAllAsync(cancellationToken)).ToList();
        list.Add(bookmark);
        await WriteAllAsync(list, cancellationToken);
    }

    public async Task RemoveAsync(string bookmarkId, CancellationToken cancellationToken = default)
    {
        var list = (await GetAllAsync(cancellationToken)).ToList();
        list.RemoveAll(b => b.Id == bookmarkId);
        await WriteAllAsync(list, cancellationToken);
    }

    public async Task<bool> ExistsByJobIdAsync(string jobId, string source, CancellationToken cancellationToken = default)
    {
        var all = await GetAllAsync(cancellationToken);
        return all.Any(b => b.JobId == jobId && b.Source == source);
    }

    private async Task WriteAllAsync(List<Bookmark> list, CancellationToken cancellationToken)
    {
        var dir = Path.GetDirectoryName(BookmarksPath)!;
        if (!Directory.Exists(dir))
            Directory.CreateDirectory(dir);
        var json = JsonSerializer.Serialize(list, Options);
        await File.WriteAllTextAsync(BookmarksPath, json, cancellationToken);
    }
}
