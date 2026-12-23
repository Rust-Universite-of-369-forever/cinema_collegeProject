namespace CinemaBooking.Models;

public class Booking
{
    public int Id { get; set; }

    public string BookingCode { get; set; } = null!;

    public string CustomerName { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string Phone { get; set; } = null!;

    public DateTime CreatedAt { get; set; }

    public string Status { get; set; } = null!;

    public DateTime? CancelledAt { get; set; }

    public int? CancelledBy { get; set; }

    public User? CancelledByUser { get; set; }

    public ICollection<BookingSeat> BookingSeats { get; set; }
        = new List<BookingSeat>();
}