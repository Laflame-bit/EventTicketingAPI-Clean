namespace EventTicketingAPI_Clean.Repository.Interface;

public interface IEmailService
{
    Task SendWelcomeEmailAsync(
        string toEmail,
        string customerName,
        string role);
    
    Task SendBookingEmailAsync(
        string toEmail,
        string customerName,
        string eventName);

    Task SendTransferEmailAsync(
        string toEmail,
        string customerName,
        string eventName);
    
    Task SendCancellationEmailAsync(
        string toEmail,
        string customerName,
        string eventName);
}