using Ticket_Flow_API.Model;

namespace Ticket_Flow_API.DTOs.Requests;

public class RegisterUserRequest
{
    public string FirstName { get; set; }

    public string LastName { get; set; }

    public string Email { get; set; }

    public string PhoneNumber { get; set; }

    public UserRole Role { get; set; }
}
