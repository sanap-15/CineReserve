namespace CineReserve.API.Models;

public class Movie
{
    public int Id { get; set; }

    // Movie title (e.g., Interstellar)
    public string Title { get; set; } = string.Empty;

    // Short synopsis shown in the UI
    public string? Description { get; set; }

    // URL of movie poster image
    public string? PosterUrl { get; set; }

    // Duration in minutes
    public int DurationMinutes { get; set; }

    // Base price for regular seats
    public decimal BasePrice { get; set; }

    // One movie can have many showtimes
    public ICollection<Showtime> Showtimes { get; set; } = new List<Showtime>();

}