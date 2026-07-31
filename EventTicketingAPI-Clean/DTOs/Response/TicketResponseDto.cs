namespace EventTicketingAPI_Clean.DTOs.Response;

public class TicketResponseDto
{
    public Guid TicketId { get; set; }

    public Guid EventId { get; set; }

    public string EventName { get; set; }

    public DateTime EventDate { get; set; }

    public string Status { get; set; }

    public DateTime BookedAt { get; set; }
}