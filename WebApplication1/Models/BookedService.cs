namespace WebApplication1.Models
{
    public class BookedService
    {
        // ОБЯЗАТЕЛЬНО: Первичный ключ должен быть public и называться Id или BookedServiceId
        public int Id { get; set; }

        public string ServiceName { get; set; } = string.Empty;
        public decimal Price { get; set; }

        // Внешний ключ
        public int BookingId { get; set; }
    }
}
