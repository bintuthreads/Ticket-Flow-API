using Microsoft.Extensions.Options;
using Ticket_Flow_API.Model;
using Ticket_Flow_API.Repositories.Interfaces;


namespace Ticket_Flow_API.Services.Implementations
{
    public class SmsService : ISmsService
    {
        private readonly TelecomAbode _telecomAbode;
        private readonly HttpClient _httpClient;
        private readonly ILogger<SmsService> _logger;

        public SmsService(
            HttpClient httpClient,
            IOptions<TelecomAbode> telecomAbode,
            ILogger<SmsService> logger)
        {
            _httpClient = httpClient;
            _telecomAbode = telecomAbode.Value;
            _logger = logger;
        }

        public async Task SendBookingSmsAsync(string phoneNumber, string eventName)
        {
            var message =
                $"Your booking for {eventName} was successful. Thank you for choosing TicketFlow.";

            await SendSmsAsync(phoneNumber, message);
        }

        public async Task SendTransferSmsAsync(string phoneNumber, string eventName)
        {
            var message =
                $"A ticket for {eventName} has been transferred to you. Enjoy the event.";

            await SendSmsAsync(phoneNumber, message);
        }

        private async Task SendSmsAsync(string phoneNumber, string message)
        {
            try
            {
                var request = new
                {
                    apiKey = _telecomAbode.ApiKey,
                    subject = _telecomAbode.SenderId,
                    bulkPhones = phoneNumber, 
                    message
                };

                var response = await _httpClient.PostAsJsonAsync(
                    _telecomAbode.BaseUrl,
                    request);

                var responseBody = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogError(
                        "SMS Sending Failed: {Response}",
                        responseBody);

                    throw new Exception(responseBody);
                }

                _logger.LogInformation(
                    "SMS sent successfully to {PhoneNumber}",
                    phoneNumber);
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Error sending SMS to {PhoneNumber}",
                    phoneNumber);

                throw;
            }
        }
    }
}