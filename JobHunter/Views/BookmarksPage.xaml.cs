using JobHunter.ViewModels;

namespace JobHunter.Views;

public partial class BookmarksPage : ContentPage
{
    public BookmarksPage(BookmarksViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        if (BindingContext is BookmarksViewModel vm)
            _ = vm.LoadCommand.ExecuteAsync(null);
    }
}
