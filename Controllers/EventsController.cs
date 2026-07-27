using Lab5_EventManagerAPI.Data;
using Lab5_EventManagerAPI.DTOs;
using Lab5_EventManagerAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Lab5_EventManagerAPI.Controllers
{
    [ApiController]
    [Route("api/events")]
    public class EventsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public EventsController(AppDbContext context)
        {
            _context = context;
        }

        // GET /api/events
        [HttpGet]
        public async Task<ActionResult<List<EventDto>>> GetAll()
        {
            var events = await _context.Events
                .Include(e => e.Attendees)
                .ToListAsync();

            var result = events.Select(e => new EventDto
            {
                Id = e.Id,
                Title = e.Title,
                Description = e.Description,
                Date = e.Date,
                Location = e.Location,
                Attendees = e.Attendees.Select(a => new AttendeeDto
                {
                    Id = a.Id,
                    Name = a.Name,
                    Email = a.Email
                }).ToList()
            }).ToList();

            return Ok(result);
        }

        // GET /api/events/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<EventDto>> GetById(int id)
        {
            var ev = await _context.Events
                .Include(e => e.Attendees)
                .FirstOrDefaultAsync(e => e.Id == id);

            if (ev == null)
                return NotFound();

            var result = new EventDto
            {
                Id = ev.Id,
                Title = ev.Title,
                Description = ev.Description,
                Date = ev.Date,
                Location = ev.Location,
                Attendees = ev.Attendees.Select(a => new AttendeeDto
                {
                    Id = a.Id,
                    Name = a.Name,
                    Email = a.Email
                }).ToList()
            };

            return Ok(result);
        }

        // POST /api/events
        [HttpPost]
        public async Task<ActionResult<EventDto>> Create(CreateEventDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var ev = new Event
            {
                Title = dto.Title,
                Description = dto.Description,
                Date = dto.Date,
                Location = dto.Location
            };

            _context.Events.Add(ev);
            await _context.SaveChangesAsync();

            var result = new EventDto
            {
                Id = ev.Id,
                Title = ev.Title,
                Description = ev.Description,
                Date = ev.Date,
                Location = ev.Location,
                Attendees = new List<AttendeeDto>()
            };

            return CreatedAtAction(nameof(GetById), new { id = ev.Id }, result);
        }

        // PUT /api/events/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, UpdateEventDto dto)
        {
            var ev = await _context.Events.FindAsync(id);

            if (ev == null)
                return NotFound();

            ev.Title = dto.Title;
            ev.Description = dto.Description;
            ev.Date = dto.Date;
            ev.Location = dto.Location;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        // DELETE /api/events/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var ev = await _context.Events.FindAsync(id);

            if (ev == null)
                return NotFound();

            _context.Events.Remove(ev);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        // POST /api/events/{eventId}/attendees
        [HttpPost("{eventId}/attendees")]
        public async Task<ActionResult<AttendeeDto>> RegisterAttendee(int eventId, RegisterAttendeeDto dto)
        {
            var ev = await _context.Events.FindAsync(eventId);

            if (ev == null)
                return NotFound();

            var attendee = new Attendee
            {
                Id = Guid.NewGuid().ToString(),
                Name = dto.Name,
                Email = dto.Email,
                EventId = eventId
            };

            _context.Attendees.Add(attendee);
            await _context.SaveChangesAsync();

            var result = new AttendeeDto
            {
                Id = attendee.Id,
                Name = attendee.Name,
                Email = attendee.Email
            };

            return CreatedAtAction(nameof(GetById), new { id = eventId }, result);
        }

        // DELETE /api/events/{eventId}/attendees/{attendeeId}
        [HttpDelete("{eventId}/attendees/{attendeeId}")]
        public async Task<IActionResult> UnregisterAttendee(int eventId, string attendeeId)
        {
            var ev = await _context.Events.FindAsync(eventId);

            if (ev == null)
                return NotFound();

            var attendee = await _context.Attendees
                .FirstOrDefaultAsync(a => a.Id == attendeeId && a.EventId == eventId);

            if (attendee == null)
                return NotFound();

            _context.Attendees.Remove(attendee);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}