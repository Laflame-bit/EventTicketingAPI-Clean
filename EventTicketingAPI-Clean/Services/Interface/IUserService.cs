using EventTicketingAPI_Clean.DTOs.Request;
using EventTicketingAPI_Clean.DTOs.Response;

namespace EventTicketingAPI_Clean.Services.Interface;

public interface IUserService
{
    Task<ApiResponse<UserResponseDto>> RegisterUserAsync(RegisterUserRequestDto request);

    Task<ApiResponse<UserTicketsResponseDto>> GetUserTicketsAsync(Guid userId);

    Task<ApiResponse<IEnumerable<UserResponseDto>>> GetAllUsersAsync();
}