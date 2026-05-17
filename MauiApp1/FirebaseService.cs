using Firebase.Database;
using Firebase.Database.Query;
using MauiApp1.Models;

namespace MauiApp1;

public class FirebaseService
{
    private readonly FirebaseClient _client;

    public FirebaseService()
    {
        _client = new FirebaseClient("https://guidanceapp-c5c8e-default-rtdb.asia-southeast1.firebasedatabase.app/");
    }

    // Save booking to Firebase
    public async Task SaveBookingAsync(BookingModel booking)
    {
        await _client
            .Child("Bookings")
            .PostAsync(booking);
    }

    // Get all bookings from Firebase
    public async Task<List<BookingModel>> GetBookingsAsync()
    {
        var bookings = await _client
            .Child("Bookings")
            .OnceAsync<BookingModel>();

        return bookings.Select(b => b.Object).ToList();
    }
}