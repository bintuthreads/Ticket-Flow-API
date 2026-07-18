namespace Ticket_Flow_API.DTOs.Responses;

public class UserResponse
{
    public Guid UserId { get; set; }

    public string FullName { get; set; }

    public string Email { get; set; }

    public string PhoneNumber { get; set; }

    public string Role { get; set; }
}