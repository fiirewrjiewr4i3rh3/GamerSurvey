namespace GamerSurvey;

public partial class HomePage : ContentPage
{
    public HomePage()
    {
        InitializeComponent();
    }

    private async void OnStartClicked(object sender, EventArgs e)
    {
        startButton.IsEnabled = false;
        try
        {
            await Navigation.PushAsync(new MainPage());
        }
        finally
        {
            startButton.IsEnabled = true;
        }
    }
}
