using MauiApp1.Models;
using MauiApp1;

namespace MauiApp1.Pages;

public partial class ManageSlots : ContentPage
{
    private readonly FirebaseService _firebaseService;

    public ManageSlots()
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

            BookingStore.Bookings = bookings;

            BookingsList.ItemsSource = null;
            BookingsList.ItemsSource = BookingStore.Bookings;
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", $"Failed to load bookings: {ex.Message}", "OK");
        }
    }
}