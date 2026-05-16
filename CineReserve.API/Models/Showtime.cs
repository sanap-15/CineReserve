namespace CineReserve.API.Models;

public class Showtime
{
    public int Id { get; set; }

    // Foreign key to Movie table
    public int MovieId { get; set; }

    // Date and time of the show
    public DateTime ShowDateTime { get; set; }

    // Hall name (Hall 1, Hall 2, etc.)
    public string HallName { get; set; } = "Hall 1";

    // Navigation property to Movie
    public Movie? Movie { get; set; }

    // One showtime can have many bookings
    public ICollection<Booking> Bookings { get; set; } = new List<Booking>();

    // One showtime can have many sold seat records
    public ICollection<TicketDetail> TicketDetails { get; set; } = new List<TicketDetail>();
}