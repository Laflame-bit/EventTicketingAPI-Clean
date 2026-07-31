using System.Net.Http.Headers;
using System.Text;
using EventTicketingAPI_Clean.Models;
using EventTicketingAPI_Clean.Repository.Interface;
using Microsoft.Extensions.Options;

namespace EventTicketingAPI_Clean.Repository.Implementation;

public class TwilioSmsService : ISmsService
{
    private readonly HttpClient _httpClient;
    private readonly Twilio _twilioSettings;
    private readonly ILogger<TwilioSmsService> _logger;

    public TwilioSmsService(
        HttpClient httpClient,
        IOptions<Twilio> twilioSettings,
        ILogger<TwilioSmsService> logger)
    {
        _httpClient = httpClient;
        _twilioSettings = twilioSettings.Value;
        _logger = logger;
    }
    public async Task SendSmsAsync(string recipientNumber, string message)
    {
        if (string.IsNullOrWhiteSpace(recipientNumber))
        {
            _logger.LogInformation("SMS sending cancelled: Recipient phone number is empty.");
            return;
        }

        if (string.IsNullOrWhiteSpace(_twilioSettings.AccountSid) ||
            string.IsNullOrWhiteSpace(_twilioSettings.AuthToken))
        {
            _logger.LogInformation("Twilio SMS sending cancelled: AccountSid or AuthToken is missing.");
            return;
        }

        // Normalize Nigerian phone numbers
        var cleanPhone = recipientNumber.Trim();

        if (cleanPhone.StartsWith("0"))
        {
            cleanPhone = "+234" + cleanPhone.Substring(1);
        }
        else if (cleanPhone.StartsWith("234"))
        {
            cleanPhone = "+" + cleanPhone;
        }

        var url =
            $"https://api.twilio.com/2010-04-01/Accounts/{_twilioSettings.AccountSid}/Messages.json";

        var payload = new Dictionary<string, string>
        {
            { "To", cleanPhone },
            { "From", _twilioSettings.FromPhoneNumber! },
            { "Body", message }
        };

        try
        {
            var authBytes = Encoding.UTF8.GetBytes(
                $"{_twilioSettings.AccountSid}:{_twilioSettings.AuthToken}");

            var base64Auth = Convert.ToBase64String(authBytes);

            var request = new HttpRequestMessage(HttpMethod.Post, url)
            {
                Content = new FormUrlEncodedContent(payload)
            };

            request.Headers.Authorization =
                new AuthenticationHeaderValue("Basic", base64Auth);

            request.Headers.Add("Accept", "application/json");

            _logger.LogInformation(
                "Sending SMS to {Phone} via Twilio...",
                cleanPhone);

            var response = await _httpClient.SendAsync(request);

            var responseContent = await response.Content.ReadAsStringAsync();

            _logger.LogInformation(
                "<========== Twilio Response ==========>\n{Response}",
                responseContent);

            if (response.IsSuccessStatusCode)
            {
                _logger.LogInformation(
                    "SMS sent successfully to {Phone}.",
                    cleanPhone);
            }
            else
            {
                _logger.LogWarning(
                    "Failed to send SMS to {Phone}. Status: {StatusCode}",
                    cleanPhone,
                    response.StatusCode);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "An error occurred while sending SMS to {Phone} via Twilio.",
                cleanPhone);
        }
    }
}