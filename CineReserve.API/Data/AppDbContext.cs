using CineReserve.API.Models;
using Microsoft.EntityFrameworkCore;

namespace CineReserve.API.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        // =========================
        // DbSet Properties (Tables)
        // =========================
        public DbSet<User> Users { get; set; }
        public DbSet<Movie> Movies { get; set; }
        public DbSet<Showtime> Showtimes { get; set; }
        public DbSet<Booking> Bookings { get; set; }
        public DbSet<TicketDetail> TicketDetails { get; set; }

        // =========================
        // Model Configuration
        // =========================
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // -------------------------
            // Decimal Precision
            // -------------------------
            modelBuilder.Entity<User>()
                .Property(u => u.CreditBalance)
                .HasColumnType("decimal(18,2)");

            modelBuilder.Entity<Movie>()
                .Property(m => m.BasePrice)
                .HasColumnType("decimal(18,2)");

            modelBuilder.Entity<Booking>()
                .Property(b => b.TotalAmount)
                .HasColumnType("decimal(18,2)");

            modelBuilder.Entity<TicketDetail>()
                .Property(td => td.Price)
                .HasColumnType("decimal(18,2)");

            // -------------------------
            // Unique Username
            // -------------------------
            modelBuilder.Entity<User>()
                .HasIndex(u => u.Username)
                .IsUnique();

            // -------------------------
            // Unique Booking Reference
            // -------------------------
            modelBuilder.Entity<Booking>()
                .HasIndex(b => b.BookingReference)
                .IsUnique();

            // -------------------------
            // Prevent Double Booking
            // Unique seat per showtime
            // -------------------------
            modelBuilder.Entity<TicketDetail>()
                .HasIndex(td => new
                {
                    td.ShowtimeId,
                    td.RowNumber,
                    td.SeatNumber
                })
                .IsUnique();

            // -------------------------
            // Fix Multiple Cascade Paths
            // TicketDetail -> Showtime
            // -------------------------
            modelBuilder.Entity<TicketDetail>()
                .HasOne(td => td.Showtime)
                .WithMany()
                .HasForeignKey(td => td.ShowtimeId)
                .OnDelete(DeleteBehavior.Restrict);

            // -------------------------
            // Seed Default Admin User
            // Username: admin
            // Password: Admin@123
            // -------------------------
            modelBuilder.Entity<User>().HasData(
                new User
                {
                    Id = 1,
                    FullName = "System Administrator",
                    Username = "admin",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin@123"),
                    Role = "Admin",
                    CreditBalance = 10000.00m
                }
            );

            base.OnModelCreating(modelBuilder);
        }
    }
}