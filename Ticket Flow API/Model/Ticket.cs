namespace Ticket_Flow_API.Model;

public class Ticket
{
    public Guid Id { get; set; }

    public Guid UserId { get; set; }

    public User User { get; set; }

    public Guid EventId { get; set; }

    public Event Event { get; set; }

    public TicketStatus Status { get; set; }

    public DateTime PurchasedAt { get; set; }
}