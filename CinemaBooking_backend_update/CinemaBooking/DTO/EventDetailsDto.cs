namespace CinemaBooking.DTO
{
    public class EventDetailsDto
    {
        public int Id { get; set; }

        public int VenueId { get; set; }

        public string Title { get; set; } = string.Empty;

        public string? Description { get; set; }

        public int DurationMinutes { get; set; }

        public string AgeRating { get; set; } = string.Empty;

        public string Genre { get; set; } = string.Empty;

        public string? PosterUrl { get; set; }

        public string VenueName { get; set; } = string.Empty;

        public string? VenueAddress { get; set; }
    }
}
