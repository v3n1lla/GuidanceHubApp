using Firebase.Database;
using Firebase.Database.Query;
using Firebase.Auth;
using Firebase.Auth.Providers;
using MauiApp1.Models;

namespace MauiApp1;

public class FirebaseService
{
    private readonly FirebaseClient _client;
    private readonly FirebaseAuthClient _authClient;

    // Counselor email
    private const string CounselorEmail = "counselor@school.com";

    public FirebaseService()
    {
        _client = new FirebaseClient("https://guidanceapp-c5c8e-default-rtdb.asia-southeast1.firebasedatabase.app/");

        var config = new FirebaseAuthConfig
        {
            ApiKey = "AIzaSyDp6DB_XPpeN1YctW4AyPiz5gslyRZhBAw",
            AuthDomain = "guidanceapp-c5c8e.firebaseapp.com",
            Providers = new FirebaseAuthProvider[]
            {
                new EmailProvider()
            }
        };

        _authClient = new FirebaseAuthClient(config);
    }

    // Login and return role
    public async Task<string> LoginAsync(string email, string password)
    {
        try
        {
            var userCredential = await _authClient.SignInWithEmailAndPasswordAsync(email, password);
            if (userCredential != null)
            {
                if (email == CounselorEmail)
                    return "Counselor";
                else
                    return "Student";
            }
            return "Failed";
        }
        catch (Exception ex)
        {
            return ex.Message; // return actual error
        }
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

    // Update booking status in Firebase
    public async Task UpdateBookingStatusAsync(BookingModel booking)
    {
        try
        {
            // Get all bookings to find the matching key
            var bookings = await _client
                .Child("Bookings")
                .OnceAsync<BookingModel>();

            // Find the matching booking by name and date
            var target = bookings.FirstOrDefault(b =>
                b.Object.Name == booking.Name &&
                b.Object.Date == booking.Date);

            if (target != null)
            {
                // Update the status
                await _client
                    .Child("Bookings")
                    .Child(target.Key)
                    .PatchAsync(new { Status = booking.Status });
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error updating status: {ex.Message}");
        }
    }
    public async Task DeleteBookingAsync(BookingModel booking)
    {
        try
        {
            var bookings = await _client
                .Child("Bookings")
                .OnceAsync<BookingModel>();

            var target = bookings.FirstOrDefault(b =>
                b.Object.Name == booking.Name &&
                b.Object.Date == booking.Date);

            if (target != null)
            {
                await _client
                    .Child("Bookings")
                    .Child(target.Key)
                    .DeleteAsync();
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error deleting booking: {ex.Message}");
        }
    }
}