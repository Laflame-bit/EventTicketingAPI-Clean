using Microsoft.EntityFrameworkCore;
using EventTicketingAPI_Clean.Data;
using EventTicketingAPI_Clean.Models;
using EventTicketingAPI_Clean.DTOs.Request;
using EventTicketingAPI_Clean.DTOs.Response;
using EventTicketingAPI_Clean.Repository.Interface;

namespace EventTicketingAPI_Clean.Repository.Implementation;

public class UserRepository : IUserRepository
{
    private readonly TicketingDbContext _context;

    public UserRepository(TicketingDbContext context)
    {
        _context = context;
    }
    
    
    public async Task<User?> GetUserByEmailAsync(string email)
    {
        return await _context.Users
            .FirstOrDefaultAsync(x => x.Email == email);
    }

    public async Task<User> CreateUserAsync(User user)
    {
        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        return user;
    }

    public async Task<User?> GetUserWithTicketsAsync(Guid userId)
    {
        return await _context.Users
            .Include(x => x.Tickets)
            .ThenInclude(t => t.Event)
            .FirstOrDefaultAsync(x => x.Id == userId);
    }

    public async Task<IEnumerable<User>> GetAllUsersAsync()
    {
        return await _context.Users
            .ToListAsync();
    }
}
    