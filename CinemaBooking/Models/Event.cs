namespace CinemaBooking.Models;

public class Event
{
    public int Id { get; set; }

    public string Title { get; set; } = null!;

    public string? Description { get; set; }

    public int DurationMinutes { get; set; }

    public string AgeRating { get; set; } = null!;

    public string Genre { get; set; } = null!;

    public string? PosterUrl { get; set; }

    public int VenueId { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public Venue Venue { get; set; } = null!;

    public ICollection<Session> Sessions { get; set; }
        = new List<Session>();

    public int? TmdbId { get; set; }
}