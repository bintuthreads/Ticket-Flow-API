using Microsoft.Extensions.Logging;
using Ticket_Flow_API.MailUtils;
using Ticket_Flow_API.Repositories.Interfaces;


namespace Ticket_Flow_API.Services.Implementations
{
    public class EmailService : IEmailService
    {
        private readonly MailUtils.MailUtils _mailUtils;
        private readonly ILogger<EmailService> _logger;

        public EmailService(
            MailUtils.MailUtils mailUtils,
            ILogger<EmailService> logger)
        {
            _mailUtils = mailUtils;
            _logger = logger;
        }
        public async Task SendBookingEmailAsync(
            string email,
            string firstName,
            string eventName)
        {
            try
            {
                await _mailUtils.SendBookingMailAsync(
                    email,
                    firstName,
                    eventName);

                _logger.LogInformation(
                    "Booking email sent successfully to {Email}",
                    email);
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Error sending booking email to {Email}",
                    email);

                throw;
            }
        }

        public async Task SendTransferEmailAsync(
            string email,
            string firstName,
            string eventName)
        {
            try
            {
                await _mailUtils.SendTransferMailAsync(
                    email,
                    firstName,
                    eventName);

                _logger.LogInformation(
                    "Transfer email sent successfully to {Email}",
                    email);
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Error sending transfer email to {Email}",
                    email);

                throw;
            }
        }
    }
}