namespace EventTicketingAPI_Clean.DTOs.Request;

public class CancelTicketRequestDto
{
    public Guid TicketId { get; set; }

    public Guid UserId { get; set; }
}