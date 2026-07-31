namespace EventTicketingAPI_Clean.Models;

public class BookingLog
{
    public Guid Id { get; set; }

    public Guid EventId { get; set; }

    public Event Event { get; set; }

    public Guid TicketId { get; set; }

    public string Action { get; set; }

    public string Description { get; set; }

    public DateTime CreatedAt { get; set; }
}