namespace Ticket_Flow_API.Model;

public class SmtpMail
{
    public string Host { get; set; }

    public int Port { get; set; }

    public string SenderName { get; set; }

    public string SenderEmail { get; set; }

    public string UserName { get; set; }

    public string Password { get; set; }
}