namespace Ticket_Flow_API.DTOs.Responses;

public class TicketResponse
{
    public Guid TicketId { get; set; }

    public string EventName { get; set; }
    
    public DateTime EventDate { get; set; }

    public string Status { get; set; }

    public DateTime PurchasedAt { get; set; }
}