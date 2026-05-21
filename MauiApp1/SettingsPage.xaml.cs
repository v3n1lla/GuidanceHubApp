using UraniumUI.Icons.MaterialIcons;

namespace MauiApp1;

public partial class SettingsPage : ContentPage
{
    public SettingsPage()
    {
        InitializeComponent();
        ThemeSwitch.IsToggled = Application.Current.UserAppTheme == AppTheme.Dark;
        UpdateThemeUI(ThemeSwitch.IsToggled);
    }

    private void OnThemeToggled(object sender, ToggledEventArgs e)
    {
        Application.Current.UserAppTheme = e.Value ? AppTheme.Dark : AppTheme.Light;
        UpdateThemeUI(e.Value);
    }

    private void UpdateThemeUI(bool isDark)
    {
        if (isDark)
        {
            ThemeIcon.Text = MaterialOutlined.Light_mode;
            ThemeLabel.Text = "Light Mode";
            ThemeSubLabel.Text = "Switch to light theme";
        }
        else
        {
            ThemeIcon.Text = MaterialOutlined.Dark_mode;
            ThemeLabel.Text = "Dark Mode";
            ThemeSubLabel.Text = "Switch to dark theme";
        }
    }
    private async void OnBackClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("..");
    }
}