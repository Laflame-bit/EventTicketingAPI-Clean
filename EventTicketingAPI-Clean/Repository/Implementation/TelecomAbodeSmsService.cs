using System.Net.Http.Headers;
using EventTicketingAPI_Clean.Models;
using EventTicketingAPI_Clean.Repository.Interface;
using Microsoft.Extensions.Options;

namespace EventTicketingAPI_Clean.Repository.Implementation;

public class TelecomAbodeSmsService : ISmsService
{
    private readonly HttpClient _httpClient;
    private readonly TelecomAbode _telecomSettings;
    private readonly ILogger<TelecomAbodeSmsService> _logger;

    public TelecomAbodeSmsService(
        HttpClient httpClient,
        IOptions<TelecomAbode> telecomSettings,
        ILogger<TelecomAbodeSmsService> logger)
    {
        _httpClient = httpClient;
        _telecomSettings = telecomSettings.Value;
        _logger = logger;
    }

    public async Task SendSmsAsync(string recipientNumber, string message)
    {
        {
            if (string.IsNullOrWhiteSpace(recipientNumber))
            {
                _logger.LogWarning("SMS cancelled because recipient phone number is empty.");
                return;
            }

            if (string.IsNullOrWhiteSpace(_telecomSettings.BaseUrl) ||
                string.IsNullOrWhiteSpace(_telecomSettings.ApiKey))
            {
                _logger.LogWarning("SMS cancelled because TelecomAbode configuration is missing.");
                return;
            }

            var rawNumbers = recipientNumber.Split(',', StringSplitOptions.RemoveEmptyEntries);

            var normalizedNumbers = new List<string>();

            foreach (var number in rawNumbers)
            {
                var phone = number.Trim();

                if (phone.StartsWith("+234"))
                {
                    phone = "0" + phone.Substring(4);
                }
                else if (phone.StartsWith("234"))
                {
                    phone = "0" + phone.Substring(3);
                }
                else if (phone.StartsWith("+"))
                {
                    phone = phone.Substring(1);
                }

                normalizedNumbers.Add(phone);
            }

            if (normalizedNumbers.Count == 0)
            {
                _logger.LogWarning("SMS cancelled because no valid phone numbers were found.");
                return;
            }

            var bulkPhones = string.Join(",", normalizedNumbers);

            var payload = new Dictionary<string, string>
            {
                { "subject", _telecomSettings.Subject },
                { "bulkPhones", bulkPhones },
                { "message", message }
            };

            try
            {
                var request = new HttpRequestMessage(HttpMethod.Post, _telecomSettings.BaseUrl)
                {
                    Content = new FormUrlEncodedContent(payload)
                };

                request.Headers.Authorization =
                    new AuthenticationHeaderValue("Bearer", _telecomSettings.ApiKey);

                request.Headers.Add("Accept", "application/json");

                _logger.LogInformation(
                    "Sending SMS to {Recipients} via TelecomAbode.",
                    bulkPhones);

                var response = await _httpClient.SendAsync(request);

                var responseBody = await response.Content.ReadAsStringAsync();

                _logger.LogInformation(
                    "TelecomAbode Response: {Response}",
                    responseBody);

                if (responseBody.Contains("\"status\":\"success\"", StringComparison.OrdinalIgnoreCase) ||
                    responseBody.Contains("\"Status\":\"success\"", StringComparison.OrdinalIgnoreCase))
                {
                    _logger.LogInformation(
                        "SMS sent successfully to {Phone}",
                        recipientNumber);
                }
                else
                {
                    _logger.LogWarning(
                        "SMS failed. TelecomAbode Response: {Response}",
                        responseBody);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "An error occurred while sending SMS to {Recipients}.",
                    bulkPhones);

            }
        }
    }
}