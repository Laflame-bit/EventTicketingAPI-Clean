namespace EventTicketingAPI_Clean.DTOs.Request;

public class CreateEventRequestDto
{
    public Guid OrganizerId { get; set; }

    public string Name { get; set; }

    public DateTime Date { get; set; }

    public int TotalCapacity { get; set; }

    public decimal TicketPrice { get; set; }
}