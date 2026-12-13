namespace GamerSurvey;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }

    private async void OnShowResultClicked(object sender, EventArgs e)
    {
        string nickname = entryNickname.Text?.Trim() ?? "";
        string email = entryEmail.Text?.Trim() ?? "";
        string? platform = rbPC.IsChecked ? "PC"
            : rbConsole.IsChecked ? "Консоль"
            : rbMobile.IsChecked ? "Мобильное устройство"
            : null;
        string? genre = pickerGenre.SelectedItem as string;

        if (nickname.Length == 0 || email.Length == 0 || platform is null || genre is null)
        {
            validationMessage.IsVisible = true;
            return;
        }

        validationMessage.IsVisible = false;
        string summary = string.Join(Environment.NewLine,
            $"Никнейм: {nickname}",
            $"Email: {email}",
            $"Дата рождения: {dpBirthDate.Date:dd.MM.yyyy}",
            $"Платформа: {platform}",
            $"Любимый жанр: {genre}",
            $"Часов в день: {sliderHours.Value:F1}",
            $"Мультиплеер: {YesNo(cbMultiplayer.IsChecked)}",
            $"Стриминг: {YesNo(cbStreaming.IsChecked)}",
            $"Уведомления: {YesNo(switchNotifications.IsToggled)}",
            $"Комментарий: {(editorComment.Text?.Trim() is { Length: > 0 } comment ? comment : "—")}");

        btnResult.IsEnabled = false;
        try
        {
            await Navigation.PushAsync(new ResultPage(summary, DemoCatalog.Find(platform, genre)));
        }
        finally
        {
            btnResult.IsEnabled = true;
        }
    }

    private void OnClearClicked(object sender, EventArgs e)
    {
        entryNickname.Text = "";
        entryEmail.Text = "";
        dpBirthDate.Date = new DateTime(2000, 1, 15);
        rbPC.IsChecked = false;
        rbConsole.IsChecked = false;
        rbMobile.IsChecked = false;
        pickerGenre.SelectedIndex = -1;
        sliderHours.Value = 3;
        cbMultiplayer.IsChecked = false;
        cbStreaming.IsChecked = false;
        switchNotifications.IsToggled = true;
        editorComment.Text = "";
        validationMessage.IsVisible = false;
    }

    private static string YesNo(bool value) => value ? "Да" : "Нет";
}
