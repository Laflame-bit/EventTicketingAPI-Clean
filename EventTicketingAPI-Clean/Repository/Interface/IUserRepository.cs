using EventTicketingAPI_Clean.DTOs.Request;
using EventTicketingAPI_Clean.DTOs.Response;
using EventTicketingAPI_Clean.Models;

namespace EventTicketingAPI_Clean.Repository.Interface;

public interface IUserRepository
{
    Task<User?> GetUserByEmailAsync(string email);

    Task<User> CreateUserAsync(User user);

    Task<User?> GetUserWithTicketsAsync(Guid userId);

    Task<IEnumerable<User>> GetAllUsersAsync();
}