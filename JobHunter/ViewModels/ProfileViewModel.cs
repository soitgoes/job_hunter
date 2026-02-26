using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using JobHunter.Core.Models;
using JobHunter.Core.Services;

namespace JobHunter.ViewModels;

public partial class ProfileViewModel : ObservableObject
{
    private readonly IProfileRepository _profileRepository;

    [ObservableProperty] private string _name = string.Empty;
    [ObservableProperty] private string _email = string.Empty;
    [ObservableProperty] private string _phone = string.Empty;
    [ObservableProperty] private string _location = string.Empty;
    [ObservableProperty] private string _summary = string.Empty;
    [ObservableProperty] private string _experience = string.Empty;
    [ObservableProperty] private string _education = string.Empty;
    [ObservableProperty] private string _resumePath = string.Empty;
    [ObservableProperty] private string _mustHavesText = string.Empty;
    [ObservableProperty] private string _niceToHavesText = string.Empty;
    [ObservableProperty] private bool _isBusy;
    [ObservableProperty] private string? _statusMessage;

    public ProfileViewModel(IProfileRepository profileRepository)
    {
        _profileRepository = profileRepository;
    }

    [RelayCommand]
    private async Task LoadAsync()
    {
        IsBusy = true;
        StatusMessage = null;
        try
        {
            var profile = await _profileRepository.GetAsync();
            if (profile != null)
            {
                Name = profile.Name;
                Email = profile.Email;
                Phone = profile.Phone;
                Location = profile.Location;
                Summary = profile.Summary;
                Experience = profile.Experience;
                Education = profile.Education;
                ResumePath = profile.ResumePath ?? string.Empty;
                MustHavesText = string.Join(Environment.NewLine, profile.MustHaves ?? new List<string>());
                NiceToHavesText = string.Join(Environment.NewLine, profile.NiceToHaves ?? new List<string>());
            }
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task SaveAsync()
    {
        IsBusy = true;
        StatusMessage = null;
        try
        {
            var profile = new UserProfile
            {
                Name = Name,
                Email = Email,
                Phone = Phone,
                Location = Location,
                Summary = Summary,
                Experience = Experience,
                Education = Education,
                ResumePath = string.IsNullOrWhiteSpace(ResumePath) ? null : ResumePath.Trim(),
                MustHaves = MustHavesText.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries).Select(t => t.Trim()).ToList(),
                NiceToHaves = NiceToHavesText.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries).Select(t => t.Trim()).ToList()
            };
            await _profileRepository.SaveAsync(profile);
            StatusMessage = "Profile saved.";
        }
        finally
        {
            IsBusy = false;
        }
    }
}
