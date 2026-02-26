using System.Collections.ObjectModel;
using System.Windows.Input;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using JobHunter.Core;
using JobHunter.Core.Models;
using JobHunter.Core.Services;

namespace JobHunter.ViewModels;

public partial class SearchViewModel : ObservableObject
{
    private readonly IReadOnlyList<IJobProvider> _providers;
    private readonly IBookmarkRepository _bookmarkRepository;
    private readonly IJobApplicationRepository _applicationRepository;
    private readonly IProfileRepository _profileRepository;
    private readonly IScoringService _scoringService;

    [ObservableProperty] private string _searchQuery = string.Empty;
    [ObservableProperty] private bool _isBusy;
    [ObservableProperty] private string? _errorMessage;

    public ObservableCollection<ScoredJob> Results { get; } = new();
    public ObservableCollection<string> ProviderNames { get; } = new();

    [ObservableProperty] private string _selectedProviderName = string.Empty;

    private IJobProvider? _selectedProvider;

    public SearchViewModel(
        IEnumerable<IJobProvider> providers,
        IBookmarkRepository bookmarkRepository,
        IJobApplicationRepository applicationRepository,
        IProfileRepository profileRepository,
        IScoringService scoringService)
    {
        _providers = providers.ToList();
        _bookmarkRepository = bookmarkRepository;
        _applicationRepository = applicationRepository;
        _profileRepository = profileRepository;
        _scoringService = scoringService;

        var defaultProvider = _providers.First();
        _selectedProviderName = defaultProvider.Name;
        _selectedProvider = defaultProvider;
        foreach (var p in _providers)
            ProviderNames.Add(p.Name);
    }

    public bool HasProfile { get; private set; }

    partial void OnSelectedProviderNameChanged(string value)
    {
        _selectedProvider = _providers.FirstOrDefault(p => p.Name == value) ?? _providers.First();
    }

    [RelayCommand]
    private async Task SearchAsync()
    {
        if (_selectedProvider == null) return;
        ErrorMessage = null;
        IsBusy = true;
        Results.Clear();
        try
        {
            HasProfile = await _profileRepository.ExistsAsync();
            var jobs = await _selectedProvider.SearchAsync(SearchQuery);
            var profile = await _profileRepository.GetAsync();
            var scored = jobs.Select(j => new ScoredJob { Job = j, Score = _scoringService.Score(j, profile) })
                .OrderByDescending(s => s.Score)
                .ToList();
            foreach (var s in scored)
                Results.Add(s);
        }
        catch (Exception ex)
        {
            ErrorMessage = ex.Message;
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task BookmarkAsync(ScoredJob? scoredJob)
    {
        if (scoredJob?.Job == null) return;
        var bookmark = new Bookmark
        {
            Id = Guid.NewGuid().ToString(),
            JobId = scoredJob.Job.Id,
            JobUrl = scoredJob.Job.Url,
            JobTitle = scoredJob.Job.Title,
            Source = scoredJob.Job.Source,
            SavedAt = DateTime.UtcNow
        };
        await _bookmarkRepository.AddAsync(bookmark);
    }

    [RelayCommand]
    private async Task ApplyAsync(ScoredJob? scoredJob)
    {
        if (scoredJob?.Job == null) return;
        var profile = await _profileRepository.GetAsync();
        if (profile == null) return;
        await _selectedProvider!.ApplyAsync(scoredJob.Job, profile);
        var app = new JobApplication
        {
            Id = Guid.NewGuid().ToString(),
            JobId = scoredJob.Job.Id,
            JobUrl = scoredJob.Job.Url,
            JobTitle = scoredJob.Job.Title,
            Source = scoredJob.Job.Source,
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
