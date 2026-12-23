namespace CinemaBooking.DTO
{
    public class SeatDto
    {
        public int Id { get; set; }

        public int RowNumber { get; set; }

        public int SeatNumber { get; set; }

        public string? SeatLabel { get; set; }

        public bool IsAvailable { get; set; }
    }
}
