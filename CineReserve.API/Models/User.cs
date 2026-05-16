namespace CineReserve.API.Models;

public class User
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string Role { get; set; } = "User";
    public decimal CreditBalance { get; set; } = 5000;

    public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
}