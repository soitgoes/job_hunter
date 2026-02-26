using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using JobHunter.Core.Models;
using JobHunter.Core.Services;

namespace JobHunter.ViewModels;

[QueryProperty(nameof(ApplicationId), nameof(ApplicationId))]
public partial class ApplicationDetailViewModel : ObservableObject
{
    private readonly IJobApplicationRepository _applicationRepository;
    private readonly ICommunicationManager _communicationManager;

    [ObservableProperty] private string _applicationId = string.Empty;
    [ObservableProperty] private JobApplication? _application;
    [ObservableProperty] private string _newNote = string.Empty;
    [ObservableProperty] private bool _hasOffer;
    [ObservableProperty] private string _offerSalaryText = string.Empty;
    [ObservableProperty] private bool _isBusy;

    public ObservableCollection<Communication> Communications { get; } = new();

    public ApplicationDetailViewModel(
        IJobApplicationRepository applicationRepository,
        ICommunicationManager communicationManager)
    {
        _applicationRepository = applicationRepository;
        _communicationManager = communicationManager;
    }

    [RelayCommand]
    private async Task LoadAsync()
    {
        if (string.IsNullOrEmpty(ApplicationId)) return;
        IsBusy = true;
        Communications.Clear();
        try
        {
            Application = await _applicationRepository.GetByIdAsync(ApplicationId);
            if (Application != null)
            {
                HasOffer = Application.HasOffer;
                OfferSalaryText = Application.OfferSalary?.ToString("N0") ?? string.Empty;
                foreach (var c in Application.Communications ?? new List<Communication>())
                    Communications.Add(c);
            }
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task AddCommunicationAsync(string? direction)
    {
        if (string.IsNullOrEmpty(ApplicationId) || string.IsNullOrWhiteSpace(NewNote)) return;
        var dir = CommunicationDirection.Outbound;
        if (string.Equals(direction, "Inbound", StringComparison.OrdinalIgnoreCase))
            dir = CommunicationDirection.Inbound;
        await _communicationManager.RecordOutreachAsync(ApplicationId, dir, NewNote.Trim());
        NewNote = string.Empty;
        await LoadAsync();
    }

    [RelayCommand]
    private async Task FlagOfferAsync()
    {
        if (string.IsNullOrEmpty(ApplicationId)) return;
        decimal? salary = null;
        if (decimal.TryParse(OfferSalaryText?.Replace(",", ""), out var s))
            salary = s;
        await _communicationManager.FlagOfferAsync(ApplicationId, salary);
        HasOffer = true;
    }

    [RelayCommand]
    private async Task UnflagOfferAsync()
    {
        if (string.IsNullOrEmpty(ApplicationId)) return;
        await _communicationManager.UnflagOfferAsync(ApplicationId);
        HasOffer = false;
        OfferSalaryText = string.Empty;
    }
}
