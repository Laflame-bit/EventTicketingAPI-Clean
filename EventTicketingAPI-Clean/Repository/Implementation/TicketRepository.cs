using Microsoft.EntityFrameworkCore;
using EventTicketingAPI_Clean.Data;
using EventTicketingAPI_Clean.Models;
using EventTicketingAPI_Clean.DTOs.Request;
using EventTicketingAPI_Clean.DTOs.Response;
using EventTicketingAPI_Clean.Repository.Interface;

namespace EventTicketingAPI_Clean.Repository.Implementation;

public class TicketRepository : ITicketRepository
{
    private readonly TicketingDbContext _context;

    public TicketRepository(TicketingDbContext context)
    {
        _context = context;
    }

    
    public async Task<User?> GetUserByIdAsync(Guid userId)
    {
        return await _context.Users
            .FirstOrDefaultAsync(x => x.Id == userId);
    }

    public async Task<User?> GetUserByEmailAsync(string email)
    {
        return await _context.Users
            .FirstOrDefaultAsync(x => x.Email == email);
    }

    public async Task<Event?> GetEventByIdAsync(Guid eventId)
    {
        return await _context.Events
            .FirstOrDefaultAsync(x => x.Id == eventId);
    }

    public async Task<Ticket?> GetTicketByIdAsync(Guid ticketId)
    {
        return await _context.Tickets
            .Include(t => t.User)
            .Include(t => t.Event)
            .FirstOrDefaultAsync(t => t.Id == ticketId);
    }

    public async Task AddTicketAsync(Ticket ticket)
    {
        await _context.Tickets.AddAsync(ticket);
    }

    public async Task UpdateTicketAsync(Ticket ticket)
    {
        _context.Tickets.Update(ticket);
        await Task.CompletedTask;
    }

    public async Task AddBookingLogAsync(BookingLog bookingLog)
    {
        await _context.BookingLogs.AddAsync(bookingLog);
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }
}