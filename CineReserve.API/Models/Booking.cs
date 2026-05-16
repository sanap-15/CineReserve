namespace CineReserve.API.Models;

public class Booking
{
    public int Id { get; set; }

    // Foreign key to Users table
    public int UserId { get; set; }

    // Foreign key to Showtimes table
    public int ShowtimeId { get; set; }

    // Unique booking reference (e.g., CR-AB12CD34)
    public string BookingReference { get; set; } = string.Empty;

    // Total amount paid
    public decimal TotalAmount { get; set; }

    // Booking timestamp
    public DateTime BookingDate { get; set; } = DateTime.UtcNow;

    // Navigation properties
    public User? User { get; set; }
    public Showtime? Showtime { get; set; }

    // Seats included in this booking
    public ICollection<TicketDetail> TicketDetails { get; set; } = new List<TicketDetail>();
}