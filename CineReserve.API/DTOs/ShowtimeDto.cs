namespace CineReserve.API.DTOs;

public class ShowtimeDto
{
    public int MovieId { get; set; }
    public DateTime ShowDateTime { get; set; }
    public string HallName { get; set; } = "Hall 1";
}