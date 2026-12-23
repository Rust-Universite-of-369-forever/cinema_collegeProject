using CinemaBooking.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CinemaBooking.Controllers;

[ApiController]
[Route("api/[controller]")]
public class HallsController : ControllerBase
{
    private readonly CinemaDbContext _context;

    public HallsController(CinemaDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> GetHalls([FromQuery] int? venueId)
    {
        var query = _context.Halls.AsNoTracking().AsQueryable();

        if (venueId.HasValue)
            query = query.Where(h => h.VenueId == venueId.Value);

        var halls = await query
            .OrderBy(h => h.Name)
            .Select(h => new
            {
                h.Id,
                h.Name,
                h.VenueId,
                h.RowsCount,
                h.SeatsPerRow
            })
            .ToListAsync();

        return Ok(halls);
    }
}
