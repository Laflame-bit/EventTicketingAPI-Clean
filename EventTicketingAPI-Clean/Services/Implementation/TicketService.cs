using EventTicketingAPI_Clean.DTOs.Request;
using EventTicketingAPI_Clean.DTOs.Response;
using EventTicketingAPI_Clean.Models;
using EventTicketingAPI_Clean.Repository.Interface;
using EventTicketingAPI_Clean.Services.Interface;

namespace EventTicketingAPI_Clean.Services.Implementation;

public class TicketService : ITicketService
{
    private readonly ITicketRepository _repository;
    private readonly ILogger<TicketService> _logger;
    private readonly IEmailService _emailService;
    private readonly ISmsService _smsService;

    public TicketService(
        ITicketRepository repository,
        ILogger<TicketService> logger,
        IEmailService emailService,
        ISmsService smsService)
    {
        _repository = repository;
        _logger = logger;
        _emailService = emailService;
        _smsService = smsService;
    }

    public async Task<ApiResponse<IEnumerable<TicketResponseDto>>> BookTicketAsync(BookTicketRequestDto request)
    {
        try
        {
            var user = await _repository.GetUserByIdAsync(request.UserId);

            if (user == null)
            {
                return ApiResponse<IEnumerable<TicketResponseDto>>
                    .FailureResponse("User not found.");
            }

            var evnt = await _repository.GetEventByIdAsync(request.EventId);

            if (evnt == null)
            {
                return ApiResponse<IEnumerable<TicketResponseDto>>
                    .FailureResponse("Event not found.");
            }

            if (evnt.AvailableSeats < request.Quantity)
            {
                return ApiResponse<IEnumerable<TicketResponseDto>>
                    .FailureResponse("Not enough seats available.");
            }

            var response = new List<TicketResponseDto>();
            for (int i = 0; i < request.Quantity; i++)
            {
                var ticket = new Ticket
                {
                    Id = Guid.NewGuid(),
                    UserId = user.Id,
                    EventId = evnt.Id,
                    Status = "Active",
                    BookedAt = DateTime.UtcNow
                };

                await _repository.AddTicketAsync(ticket);

                await _repository.AddBookingLogAsync(new BookingLog
                {
                    Id = Guid.NewGuid(),
                    EventId = evnt.Id,
                    TicketId = ticket.Id,
                    Action = "Booked",
                    Description = $"{user.FirstName} {user.LastName} booked a ticket.",
                    CreatedAt = DateTime.UtcNow
                });

                response.Add(new TicketResponseDto
                {
                    TicketId = ticket.Id,
                    EventId = evnt.Id,
                    EventName = evnt.Name,
                    EventDate = evnt.Date,
                    Status = ticket.Status,
                    BookedAt = ticket.BookedAt
                });
            }

            evnt.AvailableSeats -= request.Quantity;

            await _repository.SaveChangesAsync();
            await _emailService.SendBookingEmailAsync(
                user.Email,
                $"{user.FirstName} {user.LastName}",
                evnt.Name);

            await _smsService.SendSmsAsync(
                user.PhoneNumber,
                $"Hello {user.FirstName}, your ticket booking for '{evnt.Name}' was successful. " +
                $"You booked {request.Quantity} ticket(s). " +
                $"Please arrive early on the event date with your ticket confirmation. " +
                $"Thank you for using Event Ticketing API and we wish you a wonderful experience.");

            _logger.LogInformation(
                "{Quantity} ticket(s) booked for user {UserId} for event {EventId}",
                request.Quantity,
                user.Id,
                evnt.Id);

            return ApiResponse<IEnumerable<TicketResponseDto>>
                .SuccessResponse(response, "Ticket booked successfully.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error booking ticket.");

            return ApiResponse<IEnumerable<TicketResponseDto>>
                .FailureResponse("Error booking ticket.");

        }
    }

    public async Task<ApiResponse<TicketResponseDto>> TransferTicketAsync(TransferTicketRequestDto request)
    {
        try
        {
            var ticket = await _repository.GetTicketByIdAsync(request.TicketId);

            if (ticket == null)
            {
                return ApiResponse<TicketResponseDto>
                    .FailureResponse("Ticket not found.");
            }

            if (ticket.UserId != request.FromUserId)
            {
                return ApiResponse<TicketResponseDto>
                    .FailureResponse("Unauthorized transfer.");
            }

            if (ticket.Status != "Active")
            {
                return ApiResponse<TicketResponseDto>
                    .FailureResponse("Cancelled ticket cannot be transferred.");
            }

            var newOwner = await _repository.GetUserByEmailAsync(request.ToUserEmail);

            if (newOwner == null)
            {
                return ApiResponse<TicketResponseDto>
                    .FailureResponse("Recipient not found.");
            }

            ticket.UserId = newOwner.Id;

            await _repository.AddBookingLogAsync(new BookingLog
            {
                Id = Guid.NewGuid(),
                EventId = ticket.EventId,
                TicketId = ticket.Id,
                Action = "Transferred",
                Description = $"Ticket transferred to {newOwner.Email}",
                CreatedAt = DateTime.UtcNow
            });

            await _repository.UpdateTicketAsync(ticket);

            await _repository.SaveChangesAsync();

            await _emailService.SendTransferEmailAsync(
                newOwner.Email,
                $"{newOwner.FirstName} {newOwner.LastName}",
                ticket.Event.Name);

            await _smsService.SendSmsAsync(
                newOwner.PhoneNumber,
                $"Congratulations {newOwner.FirstName}! " +
                $"A ticket for '{ticket.Event.Name}' has been transferred to you successfully. " +
                $"You are now the registered attendee for this event.");

            _logger.LogInformation(
                "Ticket {TicketId} transferred to {Email}",
                ticket.Id,
                newOwner.Email);

            return ApiResponse<TicketResponseDto>
                .SuccessResponse(MapToResponse(ticket),
                    "Ticket transferred successfully.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error transferring ticket.");

            return ApiResponse<TicketResponseDto>
                .FailureResponse("Error transferring ticket.");
        }
    }

    public async Task<ApiResponse<bool>> CancelTicketAsync(CancelTicketRequestDto request)
    {
        try
        {
            var ticket = await _repository.GetTicketByIdAsync(request.TicketId);

            if (ticket == null)
            {
                return ApiResponse<bool>
                    .FailureResponse("Ticket not found.");
            }

            if (ticket.UserId != request.UserId)
            {
                return ApiResponse<bool>
                    .FailureResponse("Unauthorized cancellation.");
            }

            if (ticket.Status != "Active")
            {
                return ApiResponse<bool>
                    .FailureResponse("Ticket has already been cancelled.");
            }

            ticket.Status = "Cancelled";

            ticket.Event.AvailableSeats++;

            await _repository.AddBookingLogAsync(new BookingLog
            {
                Id = Guid.NewGuid(),
                EventId = ticket.EventId,
                TicketId = ticket.Id,
                Action = "Cancelled",
                Description = "Ticket cancelled by owner.",
                CreatedAt = DateTime.UtcNow
            });

            await _repository.UpdateTicketAsync(ticket);

            await _repository.SaveChangesAsync();

            await _emailService.SendCancellationEmailAsync(
                ticket.User.Email,
                $"{ticket.User.FirstName} {ticket.User.LastName}",
                ticket.Event.Name);

            await _smsService.SendSmsAsync(
                ticket.User.PhoneNumber,
                $"Hello {ticket.User.FirstName}, your ticket for '{ticket.Event.Name}' has been cancelled successfully.");

            _logger.LogInformation(
                "Ticket {TicketId} cancelled",
                ticket.Id);

            return ApiResponse<bool>
                .SuccessResponse(true, "Ticket cancelled successfully.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error cancelling ticket.");

            return ApiResponse<bool>
                .FailureResponse("Error cancelling ticket.");
        }
    }

    private static TicketResponseDto MapToResponse(Ticket ticket)
    {
        return new TicketResponseDto
        {
            TicketId = ticket.Id,
            EventId = ticket.EventId,
            EventName = ticket.Event?.Name ?? string.Empty,
            EventDate = ticket.Event?.Date ?? DateTime.MinValue,
            Status = ticket.Status,
            BookedAt = ticket.BookedAt
        };
    }
}