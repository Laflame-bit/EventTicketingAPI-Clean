namespace EventTicketingAPI_Clean.DTOs.Request;

public class RegisterUserRequestDto
{
    public string FirstName { get; set; }

    public string LastName { get; set; }

    public string Email { get; set; }

    public string PhoneNumber { get; set; }

    // Organizer or Attendee
    public string Role { get; set; }
}