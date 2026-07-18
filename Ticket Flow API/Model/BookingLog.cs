namespace Ticket_Flow_API.Model;

public class BookingLog
{
    public Guid Id { get; set; }

    public Guid TicketId { get; set; }

    public string Action { get; set; }

    public string Description { get; set; }

    public DateTime DateCreated { get; set; }
}