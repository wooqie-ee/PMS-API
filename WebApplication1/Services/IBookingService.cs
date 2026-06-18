public interface IBookingService
{
    IEnumerable<Booking> GetAll();
    Booking Create(Booking booking);
    void Update(Booking booking);
    void Delete(int id);
}