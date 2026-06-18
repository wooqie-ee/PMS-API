using Microsoft.EntityFrameworkCore;

public class AppDbContext : DbContext
{
    public DbSet<Guest> Guests { get; set; }
    public DbSet<Room> Rooms { get; set; }
    public DbSet<Booking> Bookings { get; set; }
    public DbSet<BookedService> BookedServices { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder options)
        => options.UseSqlite("Data Source=pms_hotel.db");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Настройка связей
        modelBuilder.Entity<Booking>()
            .HasOne(b => b.Guest).WithMany(g => g.Bookings).HasForeignKey(b => b.GuestId);
        modelBuilder.Entity<Booking>()
            .HasOne(b => b.Room).WithMany(r => r.Bookings).HasForeignKey(b => b.RoomId);

    }
}