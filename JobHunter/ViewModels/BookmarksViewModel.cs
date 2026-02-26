using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using JobHunter.Core;
using JobHunter.Core.Models;
using JobHunter.Core.Services;

namespace JobHunter.ViewModels;

public partial class BookmarksViewModel : ObservableObject
{
    private readonly IBookmarkRepository _bookmarkRepository;
    private readonly IProfileRepository _profileRepository;
    private readonly IJobApplicationRepository _applicationRepository;
    private readonly IReadOnlyList<IJobProvider> _providers;

    [ObservableProperty] private bool _isBusy;
    [ObservableProperty] private bool _hasProfile;

    public ObservableCollection<Bookmark> Bookmarks { get; } = new();

    public BookmarksViewModel(
        IBookmarkRepository bookmarkRepository,
        IProfileRepository profileRepository,
        IJobApplicationRepository applicationRepository,
        IEnumerable<IJobProvider> providers)
    {
        _bookmarkRepository = bookmarkRepository;
        _profileRepository = profileRepository;
        _applicationRepository = applicationRepository;
        _providers = providers.ToList();
    }

    private IJobProvider GetProvider(string source)
    {
        return _providers.FirstOrDefault(p => p.Name == source) ?? _providers.First();
    }

    [RelayCommand]
    private async Task LoadAsync()
    {
        IsBusy = true;
        Bookmarks.Clear();
        try
        {
            HasProfile = await _profileRepository.ExistsAsync();
            var all = await _bookmarkRepository.GetAllAsync();
            foreach (var b in all)
                Bookmarks.Add(b);
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task OpenUrlAsync(string? url)
    {
        if (string.IsNullOrEmpty(url)) return;
        try
        {
            await Launcher.Default.OpenAsync(url);
        }
        catch { }
    }

    [RelayCommand]
    private async Task RemoveBookmarkAsync(Bookmark? bookmark)
    {
        if (bookmark == null) return;
        await _bookmarkRepository.RemoveAsync(bookmark.Id);
        Bookmarks.Remove(bookmark);
    }

    [RelayCommand]
    private async Task ApplyFromBookmarkAsync(Bookmark? bookmark)
    {
        if (bookmark == null) return;
        var profile = await _profileRepository.GetAsync();
        if (profile == null) return;
        var job = new Job
        {
            Id = bookmark.JobId,
            Title = bookmark.JobTitle,
            Url = bookmark.JobUrl,
            Source = bookmark.Source
        };
        var provider = GetProvider(bookmark.Source);
        await provider.ApplyAsync(job, profile);
        var app = new JobApplication
        {
            Id = Guid.NewGuid().ToString(),
            JobId = bookmark.JobId,
            JobUrl = bookmark.JobUrl,
            JobTitle = bookmark.JobTitle,
            Source = bookmark.Source,
            AppliedToDateTime = DateTime.UtcNow
        };
        app.Communications.Add(new Communication
        {
            Id = Guid.NewGuid().ToString(),
            JobApplicationId = app.Id,
            Direction = CommunicationDirection.Outbound,
            Note = "Application submitted",
            RecordedAt = DateTime.UtcNow
        });
        await _applicationRepository.SaveAsync(app);
    }
}
