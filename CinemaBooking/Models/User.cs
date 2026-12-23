namespace CinemaBooking.Models;

public class User
{
    public int Id { get; set; }

    public string Username { get; set; } = null!;

    public string PasswordHash { get; set; } = null!;

    public DateTime CreatedAt { get; set; }

    public ICollection<Booking> CancelledBookings { get; set; }
        = new List<Booking>();
}