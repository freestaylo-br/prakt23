namespace prakt23;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();
        Routing.RegisterRoute(nameof(Views.AddPage), typeof(Views.AddPage));
    }
}
