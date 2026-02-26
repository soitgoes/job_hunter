using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using JobHunter.Core.Models;
using JobHunter.Core.Services;

namespace JobHunter.ViewModels;

public partial class ApplicationsViewModel : ObservableObject
{
    private readonly ICommunicationManager _communicationManager;

    [ObservableProperty] private bool _isBusy;

    public ObservableCollection<JobApplication> Applications { get; } = new();

    public ApplicationsViewModel(ICommunicationManager communicationManager)
    {
        _communicationManager = communicationManager;
    }

    [RelayCommand]
    private async Task LoadAsync()
    {
        IsBusy = true;
        Applications.Clear();
        try
        {
            var list = await _communicationManager.GetApplicationsByMostActivityAsync();
            foreach (var a in list)
                Applications.Add(a);
        }
        finally
        {
            IsBusy = false;
        }
    }
}
