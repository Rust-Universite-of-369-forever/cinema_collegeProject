
using CinemaBooking.Data;
using CinemaBooking.Models;
using CinemaBooking.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CinemaBooking.Controllers;

[ApiController]
[Route("api/tmdb")]
public class TmdbController : ControllerBase
{
    private readonly TmdbService _tmdbService;
    private readonly CinemaDbContext _context;

    public TmdbController(
        TmdbService tmdbService,
        CinemaDbContext context)
    {
        _tmdbService = tmdbService;
        _context = context;
    }

    [HttpGet("popular")]
    public async Task<IActionResult> GetPopularMovies(
        [FromQuery] int page = 1)
    {
        if (page < 1 || page > 500)
        {
            return BadRequest(new
            {
                message = "Номер страницы должен быть от 1 до 500."
            });
        }

        try
        {
            using var movies =
                await _tmdbService.GetPopularMoviesAsync(page);

            return Ok(movies.RootElement.Clone());
        }
        catch (HttpRequestException)
        {
            return StatusCode(502, new
            {
                message = "Не удалось получить данные от TMDB."
            });
        }
    }

    [Authorize]
    [HttpPost("import")]
    public async Task<IActionResult> ImportMovie(
        [FromBody] ImportMovieRequest request)
    {
        if (request.TmdbId <= 0)
        {
            return BadRequest(new
            {
                message = "Некорректный TMDB ID."
            });
        }

        var venueExists = await _context.Venues
            .AnyAsync(v => v.Id == request.VenueId);

        if (!venueExists)
        {
            return NotFound(new
            {
                message = "Кинотеатр не найден."
            });
        }

        var exists = await _context.Events
            .AnyAsync(e => e.TmdbId == request.TmdbId);

        if (exists)
        {
            return Conflict(new
            {
                message = "Этот фильм уже добавлен."
            });
        }

        try
        {
            using var movie = await _tmdbService
                .GetMovieByIdAsync(request.TmdbId);

            var root = movie.RootElement;

            var title = root.GetProperty("title").GetString();
            var description = root.GetProperty("overview").GetString();
            var duration = root.GetProperty("runtime");
            var posterPath = root.GetProperty("poster_path").GetString();

            var genres = root.GetProperty("genres")
                .EnumerateArray()
                .Select(g => g.GetProperty("name").GetString())
                .ToList();

            var newEvent = new Event
            {
                TmdbId = request.TmdbId,
                Title = title ?? "Без названия",
                Description = description,

                DurationMinutes = duration.ValueKind ==
                    System.Text.Json.JsonValueKind.Number
                    ? duration.GetInt32()
                    : 0,

                Genre = string.Join(", ", genres),
                AgeRating = "18+",

                PosterUrl = string.IsNullOrEmpty(posterPath)
                    ? null
                    : $"https://image.tmdb.org/t/p/w500{posterPath}",

                VenueId = request.VenueId,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            _context.Events.Add(newEvent);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Фильм успешно импортирован.",
                eventId = newEvent.Id,
                title = newEvent.Title,
                tmdbId = newEvent.TmdbId
            });
        }
        catch (HttpRequestException)
        {
            return StatusCode(502, new
            {
                message = "Не удалось получить фильм из TMDB."
            });
        }
    }
}

public class ImportMovieRequest
{
    public int TmdbId { get; set; }
    public int VenueId { get; set; }
}
