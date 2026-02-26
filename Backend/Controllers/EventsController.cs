using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class EventsController : ControllerBase
{
    [HttpGet]
    public IActionResult GetAll()
    {
        return Ok("All events");
    }

    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        return Ok($"Event {id}");
    }

    [HttpPost]
    public IActionResult Create()
    {
        return Ok("Event created");
    }
}