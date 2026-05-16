using System.Security.Claims;
using CineReserve.API.Data;
using CineReserve.API.DTOs;
using CineReserve.API.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CineReserve.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class BookingsController : ControllerBase
{
    private readonly AppDbContext _context;

    public BookingsController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet("seats/{showtimeId}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetSoldSeats(int showtimeId)
    {
        var seats = await _context.TicketDetails
            .Where(t => t.ShowtimeId == showtimeId)
            .Select(t => new
            {
                t.RowNumber,
                t.SeatNumber
            })
            .ToListAsync();

        return Ok(seats);
    }

    [HttpPost]
    public async Task<IActionResult> Book(BookingRequestDto dto)
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        var showtime = await _context.Showtimes
            .Include(s => s.Movie)
            .FirstAsync(s => s.Id == dto.ShowtimeId);

        var user = await _context.Users.FirstAsync(u => u.Id == userId);

        decimal total = 0;

        foreach (var seat in dto.Seats)
        {
            var price = seat.RowNumber.CompareTo("F") >= 0
                ? showtime.Movie!.BasePrice * 1.5m
                : showtime.Movie!.BasePrice;

            total += price;
        }

        if (user.CreditBalance < total)
            return BadRequest("Insufficient balance.");

        foreach (var seat in dto.Seats)
        {
            var exists = await _context.TicketDetails.AnyAsync(t =>
                t.ShowtimeId == dto.ShowtimeId &&
                t.RowNumber == seat.RowNumber &&
                t.SeatNumber == seat.SeatNumber);

            if (exists)
                return BadRequest($"Seat {seat.RowNumber}-{seat.SeatNumber} already reserved.");
        }

        user.CreditBalance -= total;

        var booking = new Booking
        {
            UserId = userId,
            ShowtimeId = dto.ShowtimeId,
            BookingReference = "CR-" + Guid.NewGuid().ToString("N")[..8].ToUpper(),
            TotalAmount = total
        };

        _context.Bookings.Add(booking);
        await _context.SaveChangesAsync();

        foreach (var seat in dto.Seats)
        {
            var price = seat.RowNumber.CompareTo("F") >= 0
                ? showtime.Movie!.BasePrice * 1.5m
                : showtime.Movie!.BasePrice;

            _context.TicketDetails.Add(new TicketDetail
            {
                BookingId = booking.Id,
                ShowtimeId = dto.ShowtimeId,
                RowNumber = seat.RowNumber,
                SeatNumber = seat.SeatNumber,
                Price = price
            });
        }

        await _context.SaveChangesAsync();

        return Ok(new BookingResponseDto
        {
            BookingReference = booking.BookingReference,
            TotalAmount = total
        });
    }
}