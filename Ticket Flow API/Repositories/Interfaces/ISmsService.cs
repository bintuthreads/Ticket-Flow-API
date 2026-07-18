namespace Ticket_Flow_API.Repositories.Interfaces;

public interface ISmsService
{
    Task SendBookingSmsAsync(string phoneNumber, string eventName);

    Task SendTransferSmsAsync(string phoneNumber, string eventName);
}