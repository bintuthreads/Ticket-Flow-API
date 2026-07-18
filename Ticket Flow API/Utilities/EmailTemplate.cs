namespace TicketFlow.API.MailUtils
{
    public static class EmailTemplates
    {
        public static string GetBookingTemplate(string firstName, string eventName)
        {
            return $@"
            <h2>Ticket Booking Successful</h2>
            <p>Hello {firstName},</p>
            <p>Your ticket for <b>{eventName}</b> has been booked successfully.</p>
            <p>Thank you for choosing TicketFlow.</p>";
        }

        public static string GetTransferTemplate(
            string firstName,
            string eventName)
        {
            return $@"
            <h2>Ticket Transfer Successful</h2>
            <p>Hello {firstName},</p>
            <p>You have received a transferred ticket for <b>{eventName}</b>.</p>
            <p>Enjoy your event.</p>";
        }
    }
}