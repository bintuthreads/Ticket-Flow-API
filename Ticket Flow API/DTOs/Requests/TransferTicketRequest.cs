namespace Ticket_Flow_API.DTOs.Requests;

public class TransferTicketRequest
{
    public Guid TicketId { get; set; }

    public Guid FromUserId { get; set; }

    public string ToUserEmail { get; set; }
}