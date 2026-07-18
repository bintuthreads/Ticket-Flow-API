using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Options;
using MimeKit;
using Ticket_Flow_API.Model;
using TicketFlow.API.MailUtils;

namespace Ticket_Flow_API.MailUtils
{
    public class MailUtils
    {
        private readonly SmtpMail _smtpMail;

        public MailUtils(IOptions<SmtpMail> smtpMail)
        {
            _smtpMail = smtpMail.Value;
        }

        public async Task SendBookingMailAsync(
            string email,
            string firstName,
            string eventName)
        {
            var subject = "Ticket Booking Confirmation";

            var body = EmailTemplates.GetBookingTemplate(
                firstName,
                eventName);

            await SendMailAsync(email, subject, body);
        }

        public async Task SendTransferMailAsync(
            string email,
            string firstName,
            string eventName)
        {
            var subject = "Ticket Transfer Notification";

            var body = EmailTemplates.GetTransferTemplate(
                firstName,
                eventName);

            await SendMailAsync(email, subject, body);
        }

        private async Task SendMailAsync(
            string recipientEmail,
            string subject,
            string body)
        {
            var message = new MimeMessage();

            message.From.Add(
                new MailboxAddress(
                    _smtpMail.SenderName,
                    _smtpMail.SenderEmail));

            message.To.Add(
                MailboxAddress.Parse(recipientEmail));

            message.Subject = subject;

            message.Body = new BodyBuilder
            {
                HtmlBody = body
            }.ToMessageBody();


            using var smtp = new SmtpClient();

            await smtp.ConnectAsync(
                _smtpMail.Host,
                _smtpMail.Port,
                SecureSocketOptions.StartTls);

            await smtp.AuthenticateAsync(
                _smtpMail.UserName,
                _smtpMail.Password);

            await smtp.SendAsync(message);

            await smtp.DisconnectAsync(true);
        }
    }
}