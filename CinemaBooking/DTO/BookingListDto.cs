
namespace CinemaBooking.DTO;

public class BookingListDto
{
    public int Id { get; set; }

    public string BookingCode { get; set; } = string.Empty;

    public string CustomerName { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string Phone { get; set; } = string.Empty;

    public string EventTitle { get; set; } = string.Empty;

    public DateTime SessionStartTime { get; set; }

    public string HallName { get; set; } = string.Empty;

    public List<string> Seats { get; set; } = new();

    public DateTime CreatedAt { get; set; }

    public string Status { get; set; } = string.Empty;
}
