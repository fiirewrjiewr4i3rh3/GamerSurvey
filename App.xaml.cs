namespace GamerSurvey;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        return new Window(new NavigationPage(new HomePage())
        {
            BarBackgroundColor = Color.FromArgb("#1C2536"),
            BarTextColor = Color.FromArgb("#F2F4F8")
        });
    }
}
