namespace Ticket_Flow_API.DTOs.Requests;

public class BookTicketRequest
{
    public Guid UserId { get; set; }

    public Guid EventId { get; set; }

    public int Quantity { get; set; }
}