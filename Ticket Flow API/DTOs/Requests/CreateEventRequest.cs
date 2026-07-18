namespace Ticket_Flow_API.DTOs.Requests;

public class CreateEventRequest
{
    public string Name { get; set; }

    public DateTime Date { get; set; }

    public int TotalCapacity { get; set; }

    public decimal TicketPrice { get; set; }

    public Guid OrganizerId { get; set; }
}