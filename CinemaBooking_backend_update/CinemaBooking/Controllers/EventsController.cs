
using CinemaBooking.Data;
using CinemaBooking.DTO;
using CinemaBooking.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CinemaBooking.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EventsController : ControllerBase
{
    private readonly CinemaDbContext _context;

    public EventsController(CinemaDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<EventListDto>>> GetEvents(
        [FromQuery] string? genre,
        [FromQuery] string? ageRating,
        [FromQuery] DateTime? date)
    {
        var query = _context.Events
            .AsNoTracking()
            .Where(e => e.IsActive)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(genre))
            query = query.Where(e => e.Genre == genre);

        if (!string.IsNullOrWhiteSpace(ageRating))
            query = query.Where(e => e.AgeRating == ageRating);

        if (date.HasValue)
        {
            var selectedDate = date.Value.Date;
            query = query.Where(e => e.Sessions.Any(s =>
                !s.IsCancelled &&
                s.StartTime >= selectedDate &&
                s.StartTime < selectedDate.AddDays(1)));
        }

        var events = await query
            .OrderBy(e => e.Title)
            .Select(e => new EventListDto
            {
                Id = e.Id,
                TmdbId = e.TmdbId,
                Title = e.Title,
                Description = e.Description,
                DurationMinutes = e.DurationMinutes,
                AgeRating = e.AgeRating,
                Genre = e.Genre,
                PosterUrl = e.PosterUrl,
                VenueName = e.Venue.Name,
                VenueAddress = e.Venue.Address
            })
            .ToListAsync();

        return Ok(events);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<EventDetailsDto>> GetEventById(int id)
    {
        var eventDto = await _context.Events
            .AsNoTracking()
            .Where(e => e.Id == id && e.IsActive)
            .Select(e => new EventDetailsDto
            {
                Id = e.Id,
                VenueId = e.VenueId,
                Title = e.Title,
                Description = e.Description,
                DurationMinutes = e.DurationMinutes,
                AgeRating = e.AgeRating,
                Genre = e.Genre,
                PosterUrl = e.PosterUrl,
                VenueName = e.Venue.Name,
                VenueAddress = e.Venue.Address
            })
            .FirstOrDefaultAsync();

        if (eventDto == null)
            return NotFound(new { Message = "Мероприятие не найдено." });

        return Ok(eventDto);
    }

    [HttpGet("{id:int}/sessions")]
    public async Task<ActionResult<IEnumerable<SessionDto>>> GetEventSessions(int id)
    {
        var eventExists = await _context.Events
            .AnyAsync(e => e.Id == id && e.IsActive);

        if (!eventExists)
            return NotFound(new { Message = "Мероприятие не найдено." });

        var sessions = await _context.Sessions
            .AsNoTracking()
            .Where(s => s.EventId == id && !s.IsCancelled)
            .OrderBy(s => s.StartTime)
            .Select(s => new SessionDto
            {
                Id = s.Id,
                StartTime = s.StartTime,
                IsCancelled = s.IsCancelled,
                HallId = s.HallId,
                HallName = s.Hall.Name
            })
            .ToListAsync();

        return Ok(sessions);
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<IActionResult> CreateEvent(CreateEventDto dto)
    {
        if (!IsValidEvent(dto.Title, dto.DurationMinutes, dto.AgeRating, dto.Genre, dto.PosterUrl))
            return BadRequest(new { Message = "Проверьте корректность данных мероприятия." });

        var venueExists = await _context.Venues.AnyAsync(v => v.Id == dto.VenueId);
        if (!venueExists)
            return BadRequest(new { Message = "Указанная площадка не найдена." });

        var newEvent = new Event
        {
            Title = dto.Title.Trim(),
            Description = dto.Description,
            DurationMinutes = dto.DurationMinutes,
            AgeRating = dto.AgeRating,
            Genre = dto.Genre.Trim(),
            PosterUrl = dto.PosterUrl,
            VenueId = dto.VenueId,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        _context.Events.Add(newEvent);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetEventById), new { id = newEvent.Id },
            new { newEvent.Id, Message = "Мероприятие создано." });
    }

    [Authorize(Roles = "Admin")]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateEvent(int id, UpdateEventDto dto)
    {
        var existingEvent = await _context.Events
            .FirstOrDefaultAsync(e => e.Id == id && e.IsActive);

        if (existingEvent == null)
            return NotFound(new { Message = "Мероприятие не найдено." });

        if (!IsValidEvent(dto.Title, dto.DurationMinutes, dto.AgeRating, dto.Genre, dto.PosterUrl))
            return BadRequest(new { Message = "Проверьте корректность данных мероприятия." });

        var venueExists = await _context.Venues.AnyAsync(v => v.Id == dto.VenueId);
        if (!venueExists)
            return BadRequest(new { Message = "Указанная площадка не найдена." });

        existingEvent.Title = dto.Title.Trim();
        existingEvent.Description = dto.Description;
        existingEvent.DurationMinutes = dto.DurationMinutes;
        existingEvent.AgeRating = dto.AgeRating;
        existingEvent.Genre = dto.Genre.Trim();
        existingEvent.PosterUrl = dto.PosterUrl;
        existingEvent.VenueId = dto.VenueId;
        existingEvent.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        return NoContent();
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteEvent(int id)
    {
        var existingEvent = await _context.Events
            .FirstOrDefaultAsync(e => e.Id == id && e.IsActive);

        if (existingEvent == null)
            return NotFound(new { Message = "Мероприятие не найдено." });

        existingEvent.IsActive = false;
        existingEvent.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();

        return Ok(new { Message = "Мероприятие удалено." });
    }

    private static bool IsValidEvent(
        string? title,
        int durationMinutes,
        string? ageRating,
        string? genre,
        string? posterUrl)
    {
        var allowedRatings = new[] { "0+", "6+", "12+", "16+", "18+" };

        return !string.IsNullOrWhiteSpace(title)
            && title.Trim().Length <= 200
            && durationMinutes > 0
            && allowedRatings.Contains(ageRating)
            && !string.IsNullOrWhiteSpace(genre)
            && genre.Trim().Length <= 100
            && (posterUrl == null || posterUrl.Length <= 500);
    }
}
