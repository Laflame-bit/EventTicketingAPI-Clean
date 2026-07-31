namespace EventTicketingAPI_Clean.DTOs.Request;

public class TransferTicketRequestDto
{
    public Guid TicketId { get; set; }

    public Guid FromUserId { get; set; }

    public string ToUserEmail { get; set; }
}