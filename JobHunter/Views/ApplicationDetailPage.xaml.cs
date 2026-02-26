using JobHunter.ViewModels;

namespace JobHunter.Views;

public partial class ApplicationDetailPage : ContentPage
{
    public ApplicationDetailPage(ApplicationDetailViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        if (BindingContext is ApplicationDetailViewModel vm)
            _ = vm.LoadCommand.ExecuteAsync(null);
    }
}
