using MauiApp1;

namespace MauiApp1;

public partial class LoginPage : ContentPage
{
    private readonly FirebaseService _firebaseService;
    private string _selectedRole = "Student";

    public LoginPage()
    {
        InitializeComponent();
        _firebaseService = new FirebaseService();
    }

    private void OnStudentTabClicked(object sender, EventArgs e)
    {
        _selectedRole = "Student";

        // Student tab - blue
        StudentTabBtn.BackgroundColor = Color.FromArgb("#1A56DB");
        StudentTabBtn.TextColor = Colors.White;
        StudentTabBtn.FontAttributes = FontAttributes.Bold;

        // Counselor tab - inactive
        CounselorTabBtn.BackgroundColor = Colors.Transparent;
        CounselorTabBtn.TextColor = Colors.Gray;
        CounselorTabBtn.FontAttributes = FontAttributes.None;

        EmailEntry.Text = string.Empty;
        PasswordEntry.Text = string.Empty;
        ErrorLabel.IsVisible = false;
    }

    private void OnCounselorTabClicked(object sender, EventArgs e)
    {
        _selectedRole = "Counselor";

        // Counselor tab - yellow
        CounselorTabBtn.BackgroundColor = Color.FromArgb("#F5A623");
        CounselorTabBtn.TextColor = Colors.White;
        CounselorTabBtn.FontAttributes = FontAttributes.Bold;

        // Student tab - inactive
        StudentTabBtn.BackgroundColor = Colors.Transparent;
        StudentTabBtn.TextColor = Colors.Gray;
        StudentTabBtn.FontAttributes = FontAttributes.None;

        EmailEntry.Text = string.Empty;
        PasswordEntry.Text = string.Empty;
        ErrorLabel.IsVisible = false;
    }

    private async void OnLoginClicked(object sender, EventArgs e)
    {
        string email = EmailEntry.Text;
        string password = PasswordEntry.Text;

        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
        {
            ErrorLabel.Text = "Please fill in all fields.";
            ErrorLabel.IsVisible = true;
            return;
        }

        ErrorLabel.IsVisible = false;
        string role = await _firebaseService.LoginAsync(email, password);

        if (role == "Student" && _selectedRole == "Student")
        {
            (Application.Current.MainPage as AppShell)?.SetRole("Student", email);
            await Shell.Current.GoToAsync("//Home");
        }
        else if (role == "Counselor" && _selectedRole == "Counselor")
        {
            (Application.Current.MainPage as AppShell)?.SetRole("Counselor", email);
            await Shell.Current.GoToAsync("//CounselorHome");
        }
        else
        {
            ErrorLabel.Text = role.Contains("INVALID_EMAIL") ? "Please enter a valid email." :
                              role.Contains("INVALID_LOGIN_CREDENTIALS") ? "Incorrect email or password." :
                              "Invalid credentials for selected role.";
            ErrorLabel.IsVisible = true;
        }
    }
}