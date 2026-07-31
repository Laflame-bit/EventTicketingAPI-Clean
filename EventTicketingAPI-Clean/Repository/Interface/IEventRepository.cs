using EventTicketingAPI_Clean.DTOs.Request;
using EventTicketingAPI_Clean.DTOs.Response;
using EventTicketingAPI_Clean.Models;

namespace EventTicketingAPI_Clean.Repository.Interface;

public interface IEventRepository
{
    Task<User?> GetOrganizerByIdAsync(Guid organizerId);

    Task<Event> CreateEventAsync(Event newEvent);

    Task<IEnumerable<Event>> GetAvailableEventsAsync();

    Task<IEnumerable<BookingLog>> GetEventAuditLogAsync(Guid eventId);
}