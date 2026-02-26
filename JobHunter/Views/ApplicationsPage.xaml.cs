using JobHunter.Core.Models;
using JobHunter.ViewModels;

namespace JobHunter.Views;

public partial class ApplicationsPage : ContentPage
{
    public ApplicationsPage(ApplicationsViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        if (BindingContext is ApplicationsViewModel vm)
            _ = vm.LoadCommand.ExecuteAsync(null);
    }

    private async void OnApplicationSelected(object? sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is JobApplication app)
        {
            await Shell.Current.GoToAsync($"{nameof(ApplicationDetailPage)}?{nameof(ApplicationDetailViewModel.ApplicationId)}={app.Id}");
        }
    }
}
