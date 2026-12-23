
using CinemaBooking.Data;
using CinemaBooking.DTO;
using CinemaBooking.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CinemaBooking.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SessionsController : ControllerBase
{
    private readonly CinemaDbContext _context;

    public SessionsController(CinemaDbContext context)
    {
        _context = context;
    }

    // GET: api/sessions/1/seats
    [HttpGet("{id:int}/seats")]
    public async Task<IActionResult> GetSeats(int id)
    {
        var session = await _context.Sessions
            .AsNoTracking()
            .Where(s => s.Id == id && !s.IsCancelled)
            .Select(s => new
            {
                s.Id,
                s.HallId
            })
            .FirstOrDefaultAsync();

        if (session == null)
        {
            return NotFound(new
            {
                message = "Сеанс не найден или отменён."
            });
        }

        var seats = await _context.Seats
    .AsNoTracking()
    .Where(seat => seat.HallId == session.HallId)
    .OrderBy(seat => seat.RowNumber)
    .ThenBy(seat => seat.SeatNumber)
    .Select(seat => new SeatDto
    {
        Id = seat.Id,
        RowNumber = seat.RowNumber,
        SeatNumber = seat.SeatNumber,
        SeatLabel = null, // заполним ниже

        IsAvailable = !_context.BookingSeats.Any(bs =>
            bs.SessionId == session.Id &&
            bs.SeatId == seat.Id &&
            bs.ReleasedAt == null)
    })
    .ToListAsync();

        for (int i = 0; i < seats.Count; i++)
        {
            seats[i].SeatLabel = (i + 1).ToString();
        }
        return Ok(seats);
    }

    // GET: api/sessions
    [Authorize(Roles = "Admin")]
    [HttpGet]
    public async Task<IActionResult> GetSessions()
    {
        var sessions = await _context.Sessions
            .AsNoTracking()
            .OrderByDescending(s => s.StartTime)
            .Select(s => new
            {
                s.Id,
                s.EventId,
                EventTitle = s.Event.Title,
                s.HallId,
                HallName = s.Hall.Name,
                VenueName = s.Event.Venue.Name,
                s.StartTime,
                s.IsCancelled
            })
            .ToListAsync();

        return Ok(sessions);
    }

    // POST: api/sessions
    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<IActionResult> CreateSession(CreateSessionDto dto)
    {
        if (dto.StartTime == default)
        {
            return BadRequest(new
            {
                message = "Укажите корректное время сеанса."
            });
        }

        var eventItem = await _context.Events
            .FirstOrDefaultAsync(e => e.Id == dto.EventId && e.IsActive);

        if (eventItem == null)
        {
            return BadRequest(new
            {
                message = "Мероприятие не найдено или неактивно."
            });
        }

        var hall = await _context.Halls
            .FirstOrDefaultAsync(h => h.Id == dto.HallId);

        if (hall == null || hall.VenueId != eventItem.VenueId)
        {
            return BadRequest(new
            {
                message = "Зал не найден или не принадлежит площадке мероприятия."
            });
        }

        var session = new Session
        {
            EventId = dto.EventId,
            HallId = dto.HallId,
            StartTime = dto.StartTime,
            IsCancelled = false
        };

        _context.Sessions.Add(session);
        await _context.SaveChangesAsync();

        return Ok(new
        {
            session.Id,
            Message = "Сеанс успешно создан."
        });
    }

    // PUT: api/sessions/1
    [Authorize(Roles = "Admin")]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateSession(
        int id,
        UpdateSessionDto dto)
    {
        var session = await _context.Sessions
            .FirstOrDefaultAsync(s => s.Id == id && !s.IsCancelled);

        if (session == null)
        {
            return NotFound(new
            {
                message = "Сеанс не найден или отменён."
            });
        }

        var eventItem = await _context.Events
            .FirstOrDefaultAsync(e => e.Id == dto.EventId && e.IsActive);

        if (eventItem == null)
        {
            return BadRequest(new
            {
                message = "Мероприятие не найдено или неактивно."
            });
        }

        var hall = await _context.Halls
            .FirstOrDefaultAsync(h => h.Id == dto.HallId);

        if (hall == null || hall.VenueId != eventItem.VenueId)
        {
            return BadRequest(new
            {
                message = "Зал не найден или не принадлежит площадке мероприятия."
            });
        }

        if (dto.StartTime == default)
        {
            return BadRequest(new
            {
                message = "Укажите корректное время сеанса."
            });
        }

        var hasBookings = await _context.BookingSeats
            .AnyAsync(bs =>
                bs.SessionId == id &&
                bs.ReleasedAt == null);

        if (hasBookings)
        {
            return Conflict(new
            {
                message = "Нельзя изменять сеанс, пока на него существуют активные бронирования."
            });
        }

        session.EventId = dto.EventId;
        session.HallId = dto.HallId;
        session.StartTime = dto.StartTime;

        await _context.SaveChangesAsync();

        return NoContent();
    }

    // DELETE: api/sessions/1
    [Authorize(Roles = "Admin")]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> CancelSession(int id)
    {
        var session = await _context.Sessions
            .FirstOrDefaultAsync(s => s.Id == id);

        if (session == null)
        {
            return NotFound(new
            {
                message = "Сеанс не найден."
            });
        }

        if (session.IsCancelled)
        {
            return BadRequest(new
            {
                message = "Сеанс уже отменён."
            });
        }

        session.IsCancelled = true;

        await _context.SaveChangesAsync();

        return Ok(new
        {
            Message = "Сеанс успешно отменён."
        });
    }
}
