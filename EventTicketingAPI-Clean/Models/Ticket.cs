namespace EventTicketingAPI_Clean.Models;

public class Ticket
{
    public Guid Id { get; set; }

    public Guid UserId { get; set; }

    public User User { get; set; }

    public Guid EventId { get; set; }

    public Event Event { get; set; }

    // Active or Cancelled
    public string Status { get; set; }

    public DateTime BookedAt { get; set; }

}