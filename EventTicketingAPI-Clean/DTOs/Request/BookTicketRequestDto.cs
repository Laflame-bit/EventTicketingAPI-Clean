namespace EventTicketingAPI_Clean.DTOs.Request;

public class BookTicketRequestDto
{
    public Guid UserId { get; set; }

    public Guid EventId { get; set; }

    public int Quantity { get; set; }
}