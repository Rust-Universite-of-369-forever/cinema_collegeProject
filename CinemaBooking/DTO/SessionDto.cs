namespace CinemaBooking.DTO
{
    public class SessionDto
    {
        public int Id { get; set; }

        public DateTime StartTime { get; set; }

        public bool IsCancelled { get; set; }

        public int HallId { get; set; }

        public string HallName { get; set; } = string.Empty;
    }
}
