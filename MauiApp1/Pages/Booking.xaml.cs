namespace MauiApp1.Pages;
using MauiApp1.Models;
using MauiApp1;

public partial class Booking : ContentPage
{
    private readonly FirebaseService _firebaseService;

    public Booking()
    {
        InitializeComponent();
        _firebaseService = new FirebaseService();
    }

    private async void OnSubmitClicked(object sender, EventArgs e)
    {
        string name = NameEntry.Text;
        string gradeSection = GradeSectionEntry.Text;
        string reason = ReasonEditor.Text;
        DateTime date = AppointmentDate.Date;
        TimeSpan time = AppointmentTime.Time;

        if (string.IsNullOrWhiteSpace(name) ||
            string.IsNullOrWhiteSpace(gradeSection) ||
            string.IsNullOrWhiteSpace(reason))
        {
            ErrorLabel.Text = "Please fill in all fields.";
            ErrorLabel.IsVisible = true;
            return;
        }

        ErrorLabel.IsVisible = false;

        string summary = $"Name: {name}\n" +
                         $"Grade & Section: {gradeSection}\n" +
                         $"Date: {date:MMMM dd, yyyy}\n" +
                         $"Time: {DateTime.Today.Add(time):hh:mm tt}\n" +
                         $"Reason: {reason}";

        bool confirm = await DisplayAlert("Confirm Appointment", summary, "Submit", "Cancel");

        if (confirm)
        {
            var booking = new BookingModel
            {
                Name = name,
                GradeSection = gradeSection,
                Date = date,
                Time = time,
                Reason = reason,
                Status = "Pending"
            };

            BookingStore.Bookings.Add(booking);

            await _firebaseService.SaveBookingAsync(booking);

            await DisplayAlert("Success", "Your appointment has been submitted!", "OK");

            NameEntry.Text = string.Empty;
            GradeSectionEntry.Text = string.Empty;
            ReasonEditor.Text = string.Empty;

            await Shell.Current.GoToAsync("//ManagedSlots");
        }
    }
}