using JobHunter.Core.Models;
using JobHunter.Core.Services;
using Xunit;

namespace JobHunter.Tests.Persistence;

public class ProfileRepositoryTests
{
    [Fact]
    public async Task SaveAndGet_RoundTripsProfile()
    {
        var basePath = Path.Combine(Path.GetTempPath(), "JobHunterTests", Guid.NewGuid().ToString("N"));
        try
        {
            var path = new AppDataPathForTest(basePath);
            var repo = new ProfileRepository(path);
            var profile = new UserProfile
            {
                Name = "Test User",
                Email = "test@example.com",
                MustHaves = new List<string> { "Remote" },
                NiceToHaves = new List<string> { "C#" }
            };
            await repo.SaveAsync(profile);
            var loaded = await repo.GetAsync();
            Assert.NotNull(loaded);
            Assert.Equal(profile.Name, loaded.Name);
            Assert.Equal(profile.Email, loaded.Email);
            Assert.True(await repo.ExistsAsync());
        }
        finally
        {
            if (Directory.Exists(basePath))
                Directory.Delete(basePath, true);
        }
    }

    private sealed class AppDataPathForTest : IAppDataPath
    {
        public AppDataPathForTest(string root) => Root = root;
        public string Root { get; }
    }
}
