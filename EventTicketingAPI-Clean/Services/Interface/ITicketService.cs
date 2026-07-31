using EventTicketingAPI_Clean.DTOs.Request;
using EventTicketingAPI_Clean.DTOs.Response;

namespace EventTicketingAPI_Clean.Services.Interface;

public interface ITicketService
{
    Task<ApiResponse<IEnumerable<TicketResponseDto>>> BookTicketAsync(
        BookTicketRequestDto request);

    Task<ApiResponse<TicketResponseDto>> TransferTicketAsync(
        TransferTicketRequestDto request);

    Task<ApiResponse<bool>> CancelTicketAsync(
        CancelTicketRequestDto request);
}