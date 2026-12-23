namespace CinemaBooking.Models;

public class Seat
{
    public int Id { get; set; }

    public int HallId { get; set; }

    public int RowNumber { get; set; }

    public int SeatNumber { get; set; }

    public string? SeatLabel { get; set; }

    public Hall Hall { get; set; } = null!;

    public ICollection<BookingSeat> BookingSeats { get; set; }
        = new List<BookingSeat>();
}