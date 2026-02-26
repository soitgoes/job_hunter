using System.Text.Json;
using JobHunter.Core.Models;

namespace JobHunter.Core.Services;

public class ProfileRepository : IProfileRepository
{
    private readonly IAppDataPath _appDataPath;
    private static readonly JsonSerializerOptions Options = new() { WriteIndented = true };

    public ProfileRepository(IAppDataPath appDataPath)
    {
        _appDataPath = appDataPath;
    }

    private string ProfilePath => Path.Combine(_appDataPath.Root, "profile.json");

    public async Task<UserProfile?> GetAsync(CancellationToken cancellationToken = default)
    {
        var path = ProfilePath;
        if (!File.Exists(path))
            return null;
        var json = await File.ReadAllTextAsync(path, cancellationToken);
        return JsonSerializer.Deserialize<UserProfile>(json);
    }

    public async Task SaveAsync(UserProfile profile, CancellationToken cancellationToken = default)
    {
        var dir = Path.GetDirectoryName(ProfilePath)!;
        if (!Directory.Exists(dir))
            Directory.CreateDirectory(dir);
        var json = JsonSerializer.Serialize(profile, Options);
        await File.WriteAllTextAsync(ProfilePath, json, cancellationToken);
    }

    public Task<bool> ExistsAsync(CancellationToken cancellationToken = default)
    {
        return Task.FromResult(File.Exists(ProfilePath));
    }
}
