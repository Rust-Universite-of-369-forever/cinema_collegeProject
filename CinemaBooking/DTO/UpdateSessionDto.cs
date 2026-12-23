
namespace CinemaBooking.DTO;

public class UpdateSessionDto
{
    public int EventId { get; set; }
    public int HallId { get; set; }
    public DateTime StartTime { get; set; }
}
