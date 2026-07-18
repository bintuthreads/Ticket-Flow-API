namespace Ticket_Flow_API.DTOs.Requests;

public class CancelTicketRequest
{
    public Guid TicketId { get; set; }

    public Guid UserId { get; set; }
}