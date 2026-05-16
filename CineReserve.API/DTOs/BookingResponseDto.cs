namespace CineReserve.API.DTOs;

public class BookingResponseDto
{
    public string BookingReference { get; set; } = string.Empty;
    public decimal TotalAmount { get; set; }
}