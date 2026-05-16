using CineReserve.API.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CineReserve.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin")]
public class AnalyticsController : ControllerBase
{
    private readonly AppDbContext _context;

    public AnalyticsController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet("movie/{movieId}")]
    public async Task<IActionResult> Get(int movieId)
    {
        var result = await _context.Movies
            .Where(m => m.Id == movieId)
            .Select(m => new
            {
                Title = m.Title,
                SeatsSold = _context.TicketDetails
                    .Count(td => td.Showtime.MovieId == movieId),

                TotalRevenue = _context.TicketDetails
                    .Where(td => td.Showtime.MovieId == movieId)
                    .Sum(td => (decimal?)td.Price) ?? 0,

                OccupancyPercentage =
                    (
                        _context.TicketDetails
                            .Count(td => td.Showtime.MovieId == movieId)
                        * 100.0m
                    ) /
                    (
                        (_context.Showtimes
                            .Count(s => s.MovieId == movieId) * 80m) == 0
                            ? 1
                            : (_context.Showtimes
                                .Count(s => s.MovieId == movieId) * 80m)
                    )
            })
            .FirstOrDefaultAsync();

        if (result == null)
            return NotFound("Movie not found.");

        return Ok(result);
    }
}