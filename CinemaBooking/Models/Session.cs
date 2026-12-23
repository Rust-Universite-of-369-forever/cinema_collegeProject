namespace CinemaBooking.Models;

public class Session
{
    public int Id { get; set; }

    public int EventId { get; set; }

    public int HallId { get; set; }

    public DateTime StartTime { get; set; }

    public bool IsCancelled { get; set; }

    public Event Event { get; set; } = null!;

    public Hall Hall { get; set; } = null!;

    public ICollection<BookingSeat> BookingSeats { get; set; }
        = new List<BookingSeat>();
}