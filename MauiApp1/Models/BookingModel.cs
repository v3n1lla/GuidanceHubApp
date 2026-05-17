namespace MauiApp1.Models;

public class BookingModel
{
    public string? Name { get; set; }
    public string? GradeSection { get; set; }
    public DateTime Date { get; set; }
    public TimeSpan Time { get; set; }
    public string? Reason { get; set; }
    public string? Status { get; set; } = "Pending";

    public Color StatusColor => Status switch
    {
        "Approved" => Color.FromArgb("#22C55E"),
        "Rejected" => Color.FromArgb("#EF4444"),
        _ => Color.FromArgb("#F5A623")
    };

    public string TimeDisplay => DateTime.Today.Add(Time).ToString("hh:mm tt");
}