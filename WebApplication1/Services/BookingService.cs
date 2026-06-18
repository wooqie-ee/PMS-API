using Microsoft.EntityFrameworkCore;

public class BookedService : IBookingService
{
    private readonly AppDbContext _context;
    public BookedService(AppDbContext context) { _context = context; }

    public IEnumerable<Booking> GetAll() => _context.Bookings.Include(b => b.Guest).Include(b => b.Room).ToList();
    public Booking Create(Booking booking) { _context.Bookings.Add(booking); _context.SaveChanges(); return booking; }
    public void Update(Booking booking) { _context.Bookings.Update(booking); _context.SaveChanges(); }
    public void Delete(int id) { var b = _context.Bookings.Find(id); if (b != null) { _context.Bookings.Remove(b); _context.SaveChanges(); } }
}