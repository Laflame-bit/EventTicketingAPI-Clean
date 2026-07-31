using EventTicketingAPI_Clean.DTOs.Request;
using EventTicketingAPI_Clean.DTOs.Response;

namespace EventTicketingAPI_Clean.Services.Interface;

public interface IEventService
{
    Task<ApiResponse<EventResponseDto>> CreateEventAsync(
        CreateEventRequestDto request);

    Task<ApiResponse<IEnumerable<EventResponseDto>>> GetAvailableEventsAsync();

    Task<ApiResponse<IEnumerable<BookingLogResponseDto>>> GetEventAuditLogAsync(
        Guid eventId);
}