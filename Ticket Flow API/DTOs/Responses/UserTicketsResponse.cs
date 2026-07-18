namespace Ticket_Flow_API.DTOs.Responses;

public class UserTicketsResponse
{
    public Guid UserId { get; set; }

    public string FullName { get; set; }

    public string Email { get; set; }

    public List<TicketResponse> Tickets { get; set; } = new();
}