namespace GamerSurvey;

public partial class ResultPage : ContentPage
{
    internal ResultPage(string summary, IReadOnlyList<DemoGame> games)
    {
        InitializeComponent();

        summaryLabel.Text = summary;
        BindableLayout.SetItemsSource(gameList, games);
        gameList.IsVisible = games.Count > 0;
        emptyMessage.IsVisible = games.Count == 0;
    }

    private async void OnEditClicked(object sender, EventArgs e)
    {
        SetButtonsEnabled(false);
        try
        {
            await Navigation.PopAsync();
        }
        finally
        {
            SetButtonsEnabled(true);
        }
    }

    private async void OnRestartClicked(object sender, EventArgs e)
    {
        SetButtonsEnabled(false);
        try
        {
            await Navigation.PopToRootAsync();
        }
        finally
        {
            SetButtonsEnabled(true);
        }
    }

    private void SetButtonsEnabled(bool enabled)
    {
        editButton.IsEnabled = enabled;
        restartButton.IsEnabled = enabled;
    }
}
