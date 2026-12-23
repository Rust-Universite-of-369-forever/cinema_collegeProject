
namespace CinemaBooking.DTO;

public class UpdateEventDto
{
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int DurationMinutes { get; set; }
    public string AgeRating { get; set; } = string.Empty;
    public string Genre { get; set; } = string.Empty;
    public string? PosterUrl { get; set; }
    public int VenueId { get; set; }
}
