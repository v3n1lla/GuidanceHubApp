using MauiApp1;

namespace MauiApp1;

public partial class LoginPage : ContentPage
{
    private readonly FirebaseService _firebaseService;
    private string _selectedRole = "Student"; // default tab
    public LoginPage()
	{
		InitializeComponent();
        _firebaseService = new FirebaseService();
    }

    // Switch to Student tab
    private void OnStudentTabClicked(object sender, EventArgs e)
    {
        _selectedRole = "Student";

        // Update tab styles
        StudentTabBtn.BackgroundColor = Color.FromArgb("#1A56DB");
        StudentTabBtn.TextColor = Colors.White;
        StudentTabBtn.FontAttributes = FontAttributes.Bold;

        CounselorTabBtn.BackgroundColor = Colors.Transparent;
        CounselorTabBtn.TextColor = Colors.Gray;
        CounselorTabBtn.FontAttributes = FontAttributes.None;

        // Clear fields
        EmailEntry.Text = string.Empty;
        PasswordEntry.Text = string.Empty;
        ErrorLabel.IsVisible = false;
    }

    private void OnCounselorTabClicked(object sender, EventArgs e)
    {
        _selectedRole = "Counselor";

        // Update tab styles
        CounselorTabBtn.BackgroundColor = Color.FromArgb("#1A56DB");
        CounselorTabBtn.TextColor = Colors.White;
        CounselorTabBtn.FontAttributes = FontAttributes.Bold;

        StudentTabBtn.BackgroundColor = Colors.Transparent;
        StudentTabBtn.TextColor = Colors.Gray;
        StudentTabBtn.FontAttributes = FontAttributes.None;

        // Clear fields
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

        try
        {
            string role = await _firebaseService.LoginAsync(email, password);

            if (role == "Student" && _selectedRole == "Student")
            {
                await Shell.Current.GoToAsync("//Home");
            }
            else if (role == "Counselor" && _selectedRole == "Counselor")
            {
                await Shell.Current.GoToAsync("//CounselorDashboard");
            }
            else
            {
                ErrorLabel.Text = role; // this will show the actual Firebase error
                ErrorLabel.IsVisible = true;
            }
        }
        catch (Exception ex)
        {
            ErrorLabel.Text = ex.Message;
            ErrorLabel.IsVisible = true;
        }
    }
}