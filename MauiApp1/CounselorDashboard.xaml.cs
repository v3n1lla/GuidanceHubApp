using MauiApp1.Models;

namespace MauiApp1;
public partial class CounselorDashboard : ContentPage
{
    private readonly FirebaseService _firebaseService;

    public CounselorDashboard()
	{
		InitializeComponent();
        _firebaseService = new FirebaseService();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadBookings();
    }
    private async Task LoadBookings()
    {
        try
        {
            var bookings = await _firebaseService.GetBookingsAsync();
            BookingsList.ItemsSource = null;
            BookingsList.ItemsSource = bookings;
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", $"Failed to load bookings: {ex.Message}", "OK");
        }
    }
    private async void OnApproveClicked(object sender, EventArgs e)
    {
        var button = sender as Button;
        var booking = button?.CommandParameter as BookingModel;

        if (booking != null)
        {
            booking.Status = "Approved";
            await _firebaseService.UpdateBookingStatusAsync(booking);
            await DisplayAlert("Success", $"{booking.Name}'s appointment has been approved!", "OK");
            await LoadBookings();
        }
    }
    private async void OnRejectClicked(object sender, EventArgs e)
    {
        var button = sender as Button;
        var booking = button?.CommandParameter as BookingModel;

        if (booking != null)
        {
            bool confirm = await DisplayAlert(
                "Reject Appointment",
                $"Are you sure you want to reject {booking.Name}'s appointment?",
                "Yes", "No");

            if (confirm)
            {
                // Delete from Firebase completely
                await _firebaseService.DeleteBookingAsync(booking);

                await DisplayAlert("Done", $"{booking.Name}'s appointment has been rejected.", "OK");

                // Refresh the list
                await LoadBookings();
            }
        }
    }
    private void OnHamburgerClicked(object sender, EventArgs e)
    {
        Shell.Current.FlyoutIsPresented = true;
    }
}