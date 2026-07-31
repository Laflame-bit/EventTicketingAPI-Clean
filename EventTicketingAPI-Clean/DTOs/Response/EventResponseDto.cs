namespace EventTicketingAPI_Clean.DTOs.Response;

public class EventResponseDto
{
    public Guid Id { get; set; }
    
    public Guid OrganizerId { get; set; }

    public string Name { get; set; }

    public DateTime Date { get; set; }

    public int TotalCapacity { get; set; }

    public int AvailableSeats { get; set; }

    public decimal TicketPrice { get; set; }
}