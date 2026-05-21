namespace MauiApp1;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();
        Routing.RegisterRoute("Settings", typeof(SettingsPage));
    }

    public void SetRole(string role, string email)
    {
        StudentMenu.IsVisible = role == "Student";
        CounselorMenu.IsVisible = role == "Counselor";
        StudentTabBar.IsVisible = role == "Student";
        CounselorTabBar.IsVisible = role == "Counselor";
        FlyoutEmailLabel.Text = email;
    }

    private async void OnSettingsClicked(object sender, EventArgs e)
    {
        FlyoutIsPresented = false;
        await GoToAsync("Settings"); 
    }

    private async void OnAboutClicked(object sender, EventArgs e)
    {
        FlyoutIsPresented = false;
        await DisplayAlert("About", "GuidanceHub v1.0\nDeveloped for guidance counseling management.", "OK");
    }

    private async void OnLogoutClicked(object sender, EventArgs e)
    {
        FlyoutIsPresented = false;
        bool confirm = await DisplayAlert("Logout", "Are you sure you want to logout?", "Yes", "No");
        if (confirm)
        {
            SetRole("", "");
            await GoToAsync("//Login");
        }
    }
}