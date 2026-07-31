namespace EventTicketingAPI_Clean.Models;

public class User
{
    public Guid Id { get; set; }
    
        public string FirstName { get; set; }
    
        public string LastName { get; set; }
    
        public string Email { get; set; }
    
        public string PhoneNumber { get; set; }
    
        // Organizer or Attendee
        public string Role { get; set; }
    
        public ICollection<Ticket> Tickets { get; set; }
            = new List<Ticket>();
    
        public ICollection<Event> Events { get; set; }
            = new List<Event>();
}