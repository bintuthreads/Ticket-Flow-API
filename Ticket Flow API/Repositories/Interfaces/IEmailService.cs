namespace Ticket_Flow_API.Repositories.Interfaces;

public interface IEmailService
{
    Task SendBookingEmailAsync(string email, string firstName, string eventName);

    Task SendTransferEmailAsync(string email, string firstName, string eventName);
}

