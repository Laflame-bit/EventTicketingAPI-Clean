using EventTicketingAPI_Clean.DTOs.Request;
using EventTicketingAPI_Clean.DTOs.Response;
using EventTicketingAPI_Clean.Models;

namespace EventTicketingAPI_Clean.Repository.Interface;

public interface ITicketRepository
{
    // For User
    Task<User?> GetUserByIdAsync(Guid userId);
    Task<User?> GetUserByEmailAsync(string email);

    // For Event
    Task<Event?> GetEventByIdAsync(Guid eventId);

    //  For Ticket
    Task<Ticket?> GetTicketByIdAsync(Guid ticketId);

    Task AddTicketAsync(Ticket ticket);

    Task UpdateTicketAsync(Ticket ticket);

    // Booking Logs
    Task AddBookingLogAsync(BookingLog bookingLog);
    
    Task SaveChangesAsync();
}