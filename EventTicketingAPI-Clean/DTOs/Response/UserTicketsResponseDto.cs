namespace EventTicketingAPI_Clean.DTOs.Response;

public class UserTicketsResponseDto
{
    public Guid UserId { get; set; }

    public string FullName { get; set; }

    public string Email { get; set; }

    public List<TicketResponseDto> Tickets { get; set; }
        = new();
}