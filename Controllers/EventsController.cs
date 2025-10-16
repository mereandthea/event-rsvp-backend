using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EventRsvpApi.Data;
using EventRsvpApi.Models;

namespace EventRsvpApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EventsController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public EventsController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: api/events
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Event>>> GetEvents()
    {
        return await _context.Events
            .Include(e => e.RSVPs)
            .ToListAsync();
    }

    // GET: api/events/{id}
    [HttpGet("{id}")]
    public async Task<ActionResult<Event>> GetEvent(int id)
    {
        var evt = await _context.Events
            .Include(e => e.RSVPs)
            .FirstOrDefaultAsync(e => e.Id == id);

        if (evt == null)
            return NotFound();

        return evt;
    }

     [HttpPost]
        public async Task<ActionResult<Event>> CreateEvent([FromBody] Event evt)
        {
            if (evt == null)
            {
                return BadRequest("Event data is required.");
            }

            _context.Events.Add(evt);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetEvent), new { id = evt.Id }, evt);
        }


    // PATCH: api/events/{id}
    [HttpPatch("{id}")]
    public async Task<IActionResult> PatchEvent(int id, Event eventPatch)
    {
        var evt = await _context.Events.FindAsync(id);
        if (evt == null)
            return NotFound();

        // Hanya update field yang dikirim (nullable check)
        if (!string.IsNullOrEmpty(eventPatch.Name))
            evt.Name = eventPatch.Name;

        if (eventPatch.Date != default)
            evt.Date = eventPatch.Date;

        if (!string.IsNullOrEmpty(eventPatch.Location))
            evt.Location = eventPatch.Location;

        await _context.SaveChangesAsync();

        return NoContent();
    }

    // DELETE: api/events/{id}
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteEvent(int id)
    {
        var evt = await _context.Events.FindAsync(id);
        if (evt == null)
            return NotFound();

        _context.Events.Remove(evt);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
