using MailKit.Net.Smtp;
using Microsoft.Extensions.Options;
using MimeKit;
using MimeKit.Text;
using EventTicketingAPI_Clean.Models;
using EventTicketingAPI_Clean.Repository.Interface;
using EventTicketingAPI_Clean.Utilities;

namespace EventTicketingAPI_Clean.Repository.Implementation;

public class EmailService : IEmailService
{
    private readonly SmtpMail _settings;
    private readonly ILogger<EmailService> _logger;

    public EmailService(
        IOptions<SmtpMail> settings,
        ILogger<EmailService> logger)
    {
        _settings = settings.Value;
        _logger = logger;
    }

    private MimeMessage CreateMessage(
        string toEmail,
        string subject)
    {
        var message = new MimeMessage();

        message.From.Add(new MailboxAddress(
            _settings.SenderName,
            _settings.SenderEmail));

        message.To.Add(
            MailboxAddress.Parse(toEmail));

        message.Subject = subject;

        return message;
    }

    public async Task SendWelcomeEmailAsync(string toEmail, string customerName, string role)
    {
        var body = MailUtils.GetWelcomeEmailHtml(
            customerName,
            role);

        var message = CreateMessage(
            toEmail,
            "Welcome to TicketFlow");

        message.Body = new TextPart(TextFormat.Html)
        {
            Text = body
        };

        try
        {
            await SendEmailAsync(message);

            _logger.LogInformation(
                "Welcome email sent to {Email}",
                toEmail);
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Error sending welcome email to {Email}",
                toEmail);
        }
        
    }

    public async Task SendBookingEmailAsync(string toEmail, string customerName, string eventName)
    {
        var body = MailUtils.GetBookingEmailHtml(
            customerName,
            eventName);

        var message = CreateMessage(
            toEmail,
            "Welcome to TicketFlow");

        message.Body = new TextPart(TextFormat.Html)
        {
            Text = body
        };

        try
        {
            await SendEmailAsync(message);

            _logger.LogInformation(
                "Welcome email sent to {Email}",
                toEmail);
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Error sending welcome email to {Email}",
                toEmail);
        }
    }
    

    public async Task SendTransferEmailAsync(string toEmail, string customerName, string eventName)
    {
        var body = MailUtils.GetTransferEmailHtml(
            customerName,
            eventName);

        var message = CreateMessage(
            toEmail,
            "Ticket Transfer");

        message.Body = new TextPart(TextFormat.Html)
        {
            Text = body
        };

        try
        {
            await SendEmailAsync(message);

            _logger.LogInformation(
                "Transfer email sent to {Email}",
                toEmail);
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Error sending transfer email to {Email}",
                toEmail);
        }
    }

    public async Task SendCancellationEmailAsync(string toEmail, string customerName, string eventName)
    {
        var body = MailUtils.GetCancellationEmailHtml(
            customerName,
            eventName);

        var message = CreateMessage(
            toEmail,
            "Ticket Cancellation");

        message.Body = new TextPart(TextFormat.Html)
        {
            Text = body
        };

        try
        {
            await SendEmailAsync(message);

            _logger.LogInformation(
                "Cancellation email sent to {Email}",
                toEmail);
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Error sending cancellation email to {Email}",
                toEmail);
        }
    }

    private async Task SendEmailAsync(MimeMessage message)
    {
        using var client = new SmtpClient();

        client.Timeout = 30000;
        
        _logger.LogInformation(
            "SMTP Server: {Server}, Port: {Port}, Username: {Username}",
            _settings.Server,
            _settings.Port,
            _settings.Username);

        try
        {
            _logger.LogInformation("SMTP Server: {Server}", _settings.Server);
            _logger.LogInformation("SMTP Port: {Port}", _settings.Port);
            _logger.LogInformation("SMTP Username: {Username}", _settings.Username);
            _logger.LogInformation("SMTP Sender: {Sender}", _settings.SenderEmail);

            await client.ConnectAsync(
                _settings.Server,
                _settings.Port,
                MailKit.Security.SecureSocketOptions.Auto);

            _logger.LogInformation("SMTP Connected.");

            await client.AuthenticateAsync(
                _settings.Username,
                _settings.Password);

            _logger.LogInformation("SMTP Authenticated.");

            await client.SendAsync(message);

            _logger.LogInformation("Email Sent.");

            await client.DisconnectAsync(true);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "SMTP Error");
            throw;
        }
    }
}