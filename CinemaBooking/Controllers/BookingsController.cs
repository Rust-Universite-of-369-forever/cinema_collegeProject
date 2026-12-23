using Microsoft.AspNetCore.Authorization;
using CinemaBooking.Data;
using CinemaBooking.DTO;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CinemaBooking.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BookingsController : ControllerBase
{
    private readonly CinemaDbContext _context;

    public BookingsController(CinemaDbContext context)
    {
        _context = context;
    }


    [HttpPost]
    public async Task<IActionResult> CreateBooking(CreateBookingDto dto)
    {
        // 1. Проверяем количество мест
        if (dto.SeatIds == null ||
            dto.SeatIds.Count == 0 ||
            dto.SeatIds.Count > 5)
        {
            return BadRequest(new
            {
                message = "Можно забронировать от 1 до 5 мест."
            });
        }

        // 2. Проверяем, что ID мест не повторяются
        if (dto.SeatIds.Distinct().Count() != dto.SeatIds.Count)
        {
            return BadRequest(new
            {
                message = "Список мест содержит повторения."
            });
        }

        // 3. Проверяем контактные данные
        if (string.IsNullOrWhiteSpace(dto.CustomerName) ||
            string.IsNullOrWhiteSpace(dto.Email) ||
            string.IsNullOrWhiteSpace(dto.Phone))
        {
            return BadRequest(new
            {
                message = "Заполните имя, email и телефон."
            });
        }

        if (dto.CustomerName.Length > 100 ||
            dto.Email.Length > 150 ||
            dto.Phone.Length > 30)
        {
            return BadRequest(new
            {
                message = "Длина одного из контактных полей превышает допустимую."
            });
        }

        // 4. Начинаем транзакцию
        await using var transaction =
            await _context.Database.BeginTransactionAsync(
                System.Data.IsolationLevel.Serializable);

        try
        {
            // 5. Получаем информацию о сеансе
            var session = await _context.Sessions
                .AsNoTracking()
                .Where(s => s.Id == dto.SessionId)
                .Select(s => new
                {
                    s.Id,
                    s.HallId,
                    s.StartTime,
                    s.IsCancelled,
                    EventTitle = s.Event.Title,
                    EventIsActive = s.Event.IsActive,
                    EventVenueId = s.Event.VenueId,
                    HallVenueId = s.Hall.VenueId,
                    HallName = s.Hall.Name,
                    VenueName = s.Event.Venue.Name,
                    VenueAddress = s.Event.Venue.Address
                })
                .FirstOrDefaultAsync();

            if (session == null ||
                session.IsCancelled ||
                !session.EventIsActive ||
                session.EventVenueId != session.HallVenueId)
            {
                return NotFound(new
                {
                    message = "Сеанс недоступен для бронирования."
                });
            }

            // 6. Получаем выбранные места
            var selectedSeats = await _context.Seats
                .Where(seat =>
                    seat.HallId == session.HallId &&
                    dto.SeatIds.Contains(seat.Id))
                .ToListAsync();

            if (selectedSeats.Count != dto.SeatIds.Count)
            {
                return BadRequest(new
                {
                    message = "Некоторые места не принадлежат залу этого сеанса."
                });
            }

            // 7. Проверяем доступность мест
            var selectedSeatIds = selectedSeats
                .Select(seat => seat.Id)
                .ToList();

            var hasOccupiedSeats = await _context.BookingSeats
                .AnyAsync(bs =>
                    bs.SessionId == session.Id &&
                    selectedSeatIds.Contains(bs.SeatId) &&
                    bs.ReleasedAt == null);

            if (hasOccupiedSeats)
            {
                return Conflict(new
                {
                    message = "Одно или несколько мест уже заняты."
                });
            }

            // 8. Создаём бронирование
            var booking = new CinemaBooking.Models.Booking
            {
                BookingCode = Guid.NewGuid()
                    .ToString("N")[..12]
                    .ToUpperInvariant(),

                CustomerName = dto.CustomerName.Trim(),
                Email = dto.Email.Trim(),
                Phone = dto.Phone.Trim(),
                Status = "Active",

                BookingSeats = selectedSeats.Select(seat =>
                    new CinemaBooking.Models.BookingSeat
                    {
                        SessionId = session.Id,
                        SeatId = seat.Id,
                        ReleasedAt = null
                    }).ToList()
            };

            _context.Bookings.Add(booking);

            // 9. Сохраняем изменения
            await _context.SaveChangesAsync();

            // 10. Завершаем транзакцию
            await transaction.CommitAsync();

            // 11. Формируем подтверждение
            var confirmation = new BookingConfirmationDto
            {
                Id = booking.Id,
                BookingCode = booking.BookingCode,
                CustomerName = booking.CustomerName,
                Email = booking.Email,
                CreatedAt = booking.CreatedAt,
                EventTitle = session.EventTitle,
                SessionStartTime = session.StartTime,
                HallName = session.HallName,

                Seats = selectedSeats.Select(seat =>
                    seat.SeatLabel ??
                    $"Ряд {seat.RowNumber}, место {seat.SeatNumber}"
                ).ToList()
            };

            return Ok(confirmation);
        }
        catch (DbUpdateException ex)
        {
            await transaction.RollbackAsync();

            var details = ex.GetBaseException().Message;

            Console.WriteLine("========== BOOKING DATABASE ERROR ==========");
            Console.WriteLine(ex.ToString());
            Console.WriteLine("=============================================");

            return Conflict(new
            {
                message = "Ошибка базы данных: " + details
            });
        }
    }


    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetBooking(int id)
    {
        var booking = await _context.Bookings
            .AsNoTracking()
            .Where(b => b.Id == id && b.Status == "Active")
            .Select(b => new BookingConfirmationDto
            {
                Id = b.Id,
                BookingCode = b.BookingCode,
                CustomerName = b.CustomerName,
                Email = b.Email,
                CreatedAt = b.CreatedAt,

                EventTitle = b.BookingSeats
                    .Select(bs => bs.Session.Event.Title)
                    .FirstOrDefault() ?? string.Empty,

                SessionStartTime = b.BookingSeats
                    .Select(bs => bs.Session.StartTime)
                    .FirstOrDefault(),

                HallName = b.BookingSeats
                    .Select(bs => bs.Session.Hall.Name)
                    .FirstOrDefault() ?? string.Empty,
                VenueName = b.BookingSeats
    .Select(bs => bs.Session.Event.Venue.Name)
    .FirstOrDefault() ?? string.Empty,

                VenueAddress = b.BookingSeats
    .Select(bs => bs.Session.Event.Venue.Address)
    .FirstOrDefault() ?? string.Empty,

                Seats = b.BookingSeats
                    .Select(bs => bs.Seat.SeatLabel ??
                        $"Ряд {bs.Seat.RowNumber}, место {bs.Seat.SeatNumber}")
                    .ToList()
            })
            .FirstOrDefaultAsync();

        if (booking == null)
        {
            return NotFound(new
            {
                message = "Бронирование не найдено."
            });
        }

        return Ok(booking);
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> CancelBooking(
        int id,
        [FromBody] CancelBookingDto? dto)
    {
        await using var transaction =
            await _context.Database.BeginTransactionAsync();

        try
        {
            var booking = await _context.Bookings
                .Include(b => b.BookingSeats)
                .FirstOrDefaultAsync(b => b.Id == id);

            if (booking == null)
            {
                return NotFound(new
                {
                    message = "Бронирование не найдено."
                });
            }

            if (booking.Status == "Cancelled")
            {
                return BadRequest(new
                {
                    message = "Бронирование уже отменено."
                });
            }

            var cancelledAt = DateTime.UtcNow;

            booking.Status = "Cancelled";
            booking.CancelledAt = cancelledAt;

            foreach (var bookingSeat in booking.BookingSeats)
            {
                if (bookingSeat.ReleasedAt == null)
                {
                    bookingSeat.ReleasedAt = cancelledAt;
                }
            }

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            return Ok(new
            {
                message = "Бронирование успешно отменено.",
                bookingId = booking.Id,
                bookingCode = booking.BookingCode,
                cancelledAt
            });
        }
        catch (DbUpdateException)
        {
            await transaction.RollbackAsync();

            return StatusCode(500, new
            {
                message = "Не удалось отменить бронирование."
            });
        }
    }

    [Authorize(Roles = "Admin")]
    [HttpGet]
    public async Task<IActionResult> GetBookings(
        [FromQuery] string? status,
        [FromQuery] DateTime? date)
    {
        var query = _context.Bookings
            .AsNoTracking()
            .AsQueryable();

        // Фильтрация по статусу
        if (!string.IsNullOrWhiteSpace(status))
        {
            if (status != "Active" && status != "Cancelled")
            {
                return BadRequest(new
                {
                    message = "Допустимые статусы: Active, Cancelled."
                });
            }

            query = query.Where(b => b.Status == status);
        }

        // Фильтрация по дате создания
        if (date.HasValue)
        {
            var startDate = date.Value.Date;
            var endDate = startDate.AddDays(1);

            query = query.Where(b =>
                b.CreatedAt >= startDate &&
                b.CreatedAt < endDate);
        }

        var bookings = await query
            .OrderByDescending(b => b.CreatedAt)
            .Select(b => new BookingListDto
            {
                Id = b.Id,
                BookingCode = b.BookingCode,
                CustomerName = b.CustomerName,
                Email = b.Email,
                Phone = b.Phone,
                CreatedAt = b.CreatedAt,
                Status = b.Status,

                EventTitle = b.BookingSeats
                    .Select(bs => bs.Session.Event.Title)
                    .FirstOrDefault() ?? string.Empty,

                SessionStartTime = b.BookingSeats
                    .Select(bs => bs.Session.StartTime)
                    .FirstOrDefault(),

                HallName = b.BookingSeats
                    .Select(bs => bs.Session.Hall.Name)
                    .FirstOrDefault() ?? string.Empty,

                Seats = b.BookingSeats
                    .Select(bs => bs.Seat.SeatLabel ??
                        $"Ряд {bs.Seat.RowNumber}, место {bs.Seat.SeatNumber}")
                    .ToList()
            })
            .ToListAsync();

        return Ok(bookings);
    }

}
