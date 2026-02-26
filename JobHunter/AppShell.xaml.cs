using JobHunter.Views;

namespace JobHunter;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();
        Routing.RegisterRoute(nameof(ApplicationDetailPage), typeof(ApplicationDetailPage));
    }
}
