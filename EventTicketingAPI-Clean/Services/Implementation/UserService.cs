using EventTicketingAPI_Clean.DTOs.Request;
using EventTicketingAPI_Clean.DTOs.Response;
using EventTicketingAPI_Clean.Models;
using EventTicketingAPI_Clean.Repository.Interface;
using EventTicketingAPI_Clean.Services.Interface;

namespace EventTicketingAPI_Clean.Services.Implementation;

public class UserService : IUserService
{
    private readonly IUserRepository _repository;
    private readonly IEmailService _emailService;
    private readonly ISmsService _smsService;
    private readonly ILogger<UserService> _logger;

    public UserService(
        IUserRepository repository,
        IEmailService emailService,
        ISmsService smsService,
        ILogger<UserService> logger)
    {
        _repository = repository;
        _emailService = emailService;
        _smsService = smsService;
        _logger = logger;
    }
    
    public async Task<ApiResponse<UserResponseDto>> RegisterUserAsync(RegisterUserRequestDto request)
    {
        try
    {
        var existingUser = await _repository.GetUserByEmailAsync(request.Email);

        if (existingUser != null)
        {
            return ApiResponse<UserResponseDto>
                .FailureResponse("Email already exists.");
        }

        var user = new User
        {
            Id = Guid.NewGuid(),
            FirstName = request.FirstName,
            LastName = request.LastName,
            Email = request.Email,
            PhoneNumber = request.PhoneNumber,
            Role = request.Role
        };

        var createdUser = await _repository.CreateUserAsync(user);

        try
        {
            await _emailService.SendWelcomeEmailAsync(
                createdUser.Email,
                $"{createdUser.FirstName} {createdUser.LastName}",
                createdUser.Role);

            await _smsService.SendSmsAsync(
                createdUser.PhoneNumber,
                $@"Welcome to Event Ticketing!

Hello {createdUser.FirstName},

Your account has been created successfully as an {createdUser.Role}.

You can now create events, book tickets and manage your activities.

Thank you for choosing Event Ticketing.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex,
                "Failed to send notification to {Email}",
                createdUser.Email);
        }

        var response = new UserResponseDto
        {
            Id = createdUser.Id,
            FullName = $"{createdUser.FirstName} {createdUser.LastName}",
            Email = createdUser.Email,
            PhoneNumber = createdUser.PhoneNumber,
            Role = createdUser.Role
        };

        _logger.LogInformation(
            "User {Email} registered successfully.",
            createdUser.Email);

        return ApiResponse<UserResponseDto>
            .SuccessResponse(response, "User registered successfully.");
    }
    catch (Exception ex)
    {
        _logger.LogError(ex,
            "Error occurred while registering user.");

        return ApiResponse<UserResponseDto>
            .FailureResponse("An error occurred while registering user.");
    }
    }

    public async Task<ApiResponse<UserTicketsResponseDto>> GetUserTicketsAsync(Guid userId)
    {
        try
        {
            var user = await _repository.GetUserWithTicketsAsync(userId);

            if (user == null)
            {
                return ApiResponse<UserTicketsResponseDto>
                    .FailureResponse("User not found.");
            }

            var response = new UserTicketsResponseDto
            {
                UserId = user.Id,
                FullName = $"{user.FirstName} {user.LastName}",
                Email = user.Email,
                Tickets = user.Tickets
                    .Where(t => t.Status == "Active")
                    .Select(t => new TicketResponseDto
                    {
                        TicketId = t.Id,
                        EventId = t.EventId,
                        EventName = t.Event.Name,
                        EventDate = t.Event.Date,
                        Status = t.Status,
                        BookedAt = t.BookedAt
                    }).ToList()
            };

            return ApiResponse<UserTicketsResponseDto>
                .SuccessResponse(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving user tickets.");

            return ApiResponse<UserTicketsResponseDto>
                .FailureResponse("Unable to retrieve user tickets.");
        }
    }

    public async Task<ApiResponse<IEnumerable<UserResponseDto>>> GetAllUsersAsync()
    {
        try
        {
            var users = await _repository.GetAllUsersAsync();

            var response = users.Select(u => new UserResponseDto
            {
                Id = u.Id,
                FullName = $"{u.FirstName} {u.LastName}",
                Email = u.Email,
                PhoneNumber = u.PhoneNumber,
                Role = u.Role
            });

            return ApiResponse<IEnumerable<UserResponseDto>>
                .SuccessResponse(response, "Users retrieved successfully.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving users.");

            return ApiResponse<IEnumerable<UserResponseDto>>
                .FailureResponse("An error occurred while retrieving users.");
        }
    }
}