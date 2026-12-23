namespace CinemaBooking.Models;

public class Hall
{
    public int Id { get; set; }

    public int VenueId { get; set; }

    public string Name { get; set; } = null!;

    public int RowsCount { get; set; }

    public int SeatsPerRow { get; set; }

    public Venue Venue { get; set; } = null!;

    public ICollection<Seat> Seats { get; set; }
        = new List<Seat>();

    public ICollection<Session> Sessions { get; set; }
        = new List<Session>();
}