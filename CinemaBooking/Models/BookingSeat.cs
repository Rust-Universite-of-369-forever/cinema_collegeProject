namespace CinemaBooking.Models;

public class BookingSeat
{
    public int Id { get; set; }

    public int BookingId { get; set; }

    public int SessionId { get; set; }

    public int SeatId { get; set; }

    public DateTime? ReleasedAt { get; set; }

    public Booking Booking { get; set; } = null!;

    public Session Session { get; set; } = null!;

    public Seat Seat { get; set; } = null!;
}