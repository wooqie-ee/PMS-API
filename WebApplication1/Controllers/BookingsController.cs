using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;

[ApiController]
[Route("api/[controller]")]
public class BookingsController : ControllerBase
{
    private readonly IBookingService _service;
    private readonly IHubContext<PmsHub> _hub;

    public BookingsController(IBookingService service, IHubContext<PmsHub> hub)
    {
        _service = service;
        _hub = hub;
    }

    [HttpGet] public IActionResult Get() => Ok(_service.GetAll());

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] Booking booking)
    {
        var created = _service.Create(booking);
        await _hub.Clients.All.SendAsync("ReceiveUpdate", "Новая бронь");
        return Ok(created);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] Booking booking)
    {
        booking.Id = id;
        _service.Update(booking);
        await _hub.Clients.All.SendAsync("ReceiveUpdate", "Бронь обновлена");
        return Ok();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        _service.Delete(id);
        await _hub.Clients.All.SendAsync("ReceiveUpdate", "Бронь удалена");
        return Ok();
    }
}