namespace CineReserve.API.DTOs;

public class MovieDto
{
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? PosterUrl { get; set; }
    public int DurationMinutes { get; set; }
    public decimal BasePrice { get; set; }
}