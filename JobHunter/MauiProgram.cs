using JobHunter.Core;
using JobHunter.Core.Providers;
using JobHunter.Core.Services;
using JobHunter.ViewModels;
using JobHunter.Views;
using Microsoft.Extensions.Logging;

namespace JobHunter;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
            });

        var appDataPath = new AppDataPath();
        var root = appDataPath.Root;
        if (!Directory.Exists(root))
            Directory.CreateDirectory(root);

        builder.Services.AddSingleton<IAppDataPath>(appDataPath);
        builder.Services.AddSingleton<IProfileRepository, ProfileRepository>();
        builder.Services.AddSingleton<IBookmarkRepository, BookmarkRepository>();
        builder.Services.AddSingleton<IJobApplicationRepository, JobApplicationRepository>();
        builder.Services.AddSingleton<IScoringService, ScoringService>();
        builder.Services.AddSingleton<ICommunicationManager, CommunicationManager>();

        builder.Services.AddSingleton<IJobProvider, DummyJobProvider>();
        builder.Services.AddSingleton<IJobProvider, ZipRecruiterJobProvider>();
        builder.Services.AddSingleton<IJobProvider, IndeedJobProvider>();
        builder.Services.AddSingleton<IJobProvider, LinkedInJobProvider>();

        builder.Services.AddTransient<SearchViewModel>();
        builder.Services.AddTransient<BookmarksViewModel>();
        builder.Services.AddTransient<ApplicationsViewModel>();
        builder.Services.AddTransient<ProfileViewModel>();
        builder.Services.AddTransient<ApplicationDetailViewModel>();

        builder.Services.AddTransient<SearchPage>();
        builder.Services.AddTransient<BookmarksPage>();
        builder.Services.AddTransient<ApplicationsPage>();
        builder.Services.AddTransient<ProfilePage>();
        builder.Services.AddTransient<ApplicationDetailPage>();

return builder.Build();
    }
}
