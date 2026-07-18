namespace Ticket_Flow_API.DTOs.Responses;

public class EventResponse
{
    public Guid EventId { get; set; }

    public string Name { get; set; }

    public DateTime Date { get; set; }

    public int AvailableSeats { get; set; }

    public decimal TicketPrice { get; set; }
}