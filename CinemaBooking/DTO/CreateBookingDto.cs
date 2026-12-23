namespace CinemaBooking.DTO
{
    public class CreateBookingDto
    {
        public int SessionId { get; set; }

        public List<int> SeatIds { get; set; } = new();

        public string CustomerName { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string Phone { get; set; } = string.Empty;
    }
}
