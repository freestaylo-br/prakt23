using prakt23.Infrastructure;

namespace prakt23;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        Window window = new(new AppShell());
        window.Destroying += ToDoList.SaveData;
        return window;
    }

    protected override void OnSleep()
    {
        ToDoList.SaveData();
    }
}
