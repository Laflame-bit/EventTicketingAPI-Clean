namespace EventTicketingAPI_Clean.Models;

public class Event
{
    public Guid Id { get; set; }

    public string Name { get; set; }

    public DateTime Date { get; set; }

    public int TotalCapacity { get; set; }

    public int AvailableSeats { get; set; }

    public decimal TicketPrice { get; set; }

    // Organizer
    public Guid OrganizerId { get; set; }

    public User Organizer { get; set; }

    public ICollection<Ticket> Tickets { get; set; }
        = new List<Ticket>();

    public ICollection<BookingLog> BookingLogs { get; set; }
        = new List<BookingLog>();
}