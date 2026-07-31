using Microsoft.EntityFrameworkCore;
using EventTicketingAPI_Clean.Models;
using EventTicketingAPI_Clean.Data;
using EventTicketingAPI_Clean.DTOs.Request;
using EventTicketingAPI_Clean.DTOs.Response;
using EventTicketingAPI_Clean.Repository.Interface;

namespace EventTicketingAPI_Clean.Repository.Implementation;

public class EventRepository : IEventRepository
{
    private readonly TicketingDbContext _context;

    public EventRepository(TicketingDbContext context)
    {
        _context = context;
    }

    
    public async Task<User?> GetOrganizerByIdAsync(Guid organizerId)
    {
        return await _context.Users
            .FirstOrDefaultAsync(u => u.Id == organizerId);
    }

    public async Task<Event> CreateEventAsync(Event newEvent)
    {
        _context.Events.Add(newEvent);
        await _context.SaveChangesAsync();

        return newEvent;
    }

    public async Task<IEnumerable<Event>> GetAvailableEventsAsync()
    {
        return await _context.Events
            .Where(e => e.AvailableSeats > 0 &&
                        e.Date > DateTime.UtcNow)
            .ToListAsync();
    }

    public async Task<IEnumerable<BookingLog>> GetEventAuditLogAsync(Guid eventId)
    {
        return await _context.BookingLogs
            .Where(b => b.EventId == eventId)
            .OrderBy(b => b.CreatedAt)
            .ToListAsync();
    }
}