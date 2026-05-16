namespace CineReserve.API.Models;

public class TicketDetail
{
    public int Id { get; set; }

    // Foreign key to Bookings table
    public int BookingId { get; set; }

    // Foreign key to Showtimes table
    public int ShowtimeId { get; set; }

    // Seat row (A-H)
    public string RowNumber { get; set; } = string.Empty;

    // Seat number (1-10)
    public int SeatNumber { get; set; }

    // Price charged for this seat
    public decimal Price { get; set; }

    // Navigation properties
    public Booking? Booking { get; set; }
    public Showtime? Showtime { get; set; }
}