namespace EventTicketingAPI_Clean.DTOs.Response;

public class BookingLogResponseDto
{
    public Guid TicketId { get; set; }

    public string Action { get; set; }

    public string Description { get; set; }

    public DateTime CreatedAt { get; set; }
}