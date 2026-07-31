namespace EventTicketingAPI_Clean.Repository.Interface;

public interface ISmsService
{
    Task SendSmsAsync(string recipientNumber, string message);
}