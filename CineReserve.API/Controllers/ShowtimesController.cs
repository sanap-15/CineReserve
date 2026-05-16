using CineReserve.API.Data;
using CineReserve.API.DTOs;
using CineReserve.API.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CineReserve.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ShowtimesController : ControllerBase
{
    private readonly AppDbContext _context;

    public ShowtimesController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet("movie/{movieId}")]
    public async Task<IActionResult> GetByMovie(int movieId)
    {
        var showtimes = await _context.Showtimes
            .Where(s => s.MovieId == movieId)
            .OrderBy(s => s.ShowDateTime)
            .ToListAsync();

        return Ok(showtimes);
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<IActionResult> Create(ShowtimeDto dto)
    {
        var showtime = new Showtime
        {
            MovieId = dto.MovieId,
            ShowDateTime = dto.ShowDateTime,
            HallName = dto.HallName
        };

        _context.Showtimes.Add(showtime);
        await _context.SaveChangesAsync();

        return Ok(showtime);
    }
}