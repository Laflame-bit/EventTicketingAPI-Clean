using EventTicketingAPI_Clean.DTOs.Request;
using EventTicketingAPI_Clean.DTOs.Response;
using EventTicketingAPI_Clean.Models;
using EventTicketingAPI_Clean.Repository.Interface;
using EventTicketingAPI_Clean.Services.Interface;

namespace EventTicketingAPI_Clean.Services.Implementation;

public class EventService : IEventService
{
    private readonly IEventRepository _repository;
    private readonly ILogger<EventService> _logger;

    public EventService(
        IEventRepository repository,
        ILogger<EventService> logger)
    {
        _repository = repository;
        _logger = logger;
    }
    
    public async Task<ApiResponse<EventResponseDto>> CreateEventAsync(CreateEventRequestDto request)
    {
        try
        {
            var organizer = await _repository.GetOrganizerByIdAsync(request.OrganizerId);

            if (organizer == null)
            {
                return ApiResponse<EventResponseDto>
                    .FailureResponse("Organizer not found.");
            }

            if (organizer.Role != "Organizer")
            {
                return ApiResponse<EventResponseDto>
                    .FailureResponse("Only organizers can create events.");
            }

            var newEvent = new Event
            {
                Id = Guid.NewGuid(),
                Name = request.Name,
                Date = request.Date,
                TotalCapacity = request.TotalCapacity,
                AvailableSeats = request.TotalCapacity,
                TicketPrice = request.TicketPrice,
                OrganizerId = request.OrganizerId
            };

            var createdEvent = await _repository.CreateEventAsync(newEvent);

            var response = MapToResponse(createdEvent);

            _logger.LogInformation(
                "Event {EventName} created successfully.",
                createdEvent.Name);

            return ApiResponse<EventResponseDto>
                .SuccessResponse(response, "Event created successfully.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating event.");

            return ApiResponse<EventResponseDto>
                .FailureResponse("Error creating event.");
        }
    }

    public async Task<ApiResponse<IEnumerable<EventResponseDto>>> GetAvailableEventsAsync()
    {
        try
        {
            var events = await _repository.GetAvailableEventsAsync();

            var response = events.Select(MapToResponse);

            return ApiResponse<IEnumerable<EventResponseDto>>
                .SuccessResponse(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving events.");

            return ApiResponse<IEnumerable<EventResponseDto>>
                .FailureResponse("Error retrieving events.");
        }
    }

    public async Task<ApiResponse<IEnumerable<BookingLogResponseDto>>> GetEventAuditLogAsync(Guid eventId)
    {
        try
        {
            var logs = await _repository.GetEventAuditLogAsync(eventId);

            var response = logs.Select(log => new BookingLogResponseDto
            {
                TicketId = log.TicketId,
                Action = log.Action,
                Description = log.Description,
                CreatedAt = log.CreatedAt
            });

            return ApiResponse<IEnumerable<BookingLogResponseDto>>
                .SuccessResponse(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving audit log.");

            return ApiResponse<IEnumerable<BookingLogResponseDto>>
                .FailureResponse("Error retrieving audit log.");
        }
        
    }

    private static EventResponseDto MapToResponse(Event e)
    {
        return new EventResponseDto
        {
            Id = e.Id,
            OrganizerId = e.OrganizerId,
            Name = e.Name,
            Date = e.Date,
            TotalCapacity = e.TotalCapacity,
            AvailableSeats = e.AvailableSeats,
            TicketPrice = e.TicketPrice
        };
    }
}