namespace Ticket_Flow_API.Model;

public class User
{
    public Guid Id { get; set; }

    public string FirstName { get; set; }

    public string LastName { get; set; }

    public string Email { get; set; }

    public string PhoneNumber { get; set; }

    public UserRole Role { get; set; }

    public ICollection<Ticket> Tickets { get; set; }
}