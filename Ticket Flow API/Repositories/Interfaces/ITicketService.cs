using Ticket_Flow_API.DTOs.Requests;
using Ticket_Flow_API.DTOs.Responses;
using Ticket_Flow_API.Helper;

public interface ITicketService
{
    // User
    Task<ApiResponse<UserResponse>> RegisterUserAsync(RegisterUserRequest request);
    Task<ApiResponse<UserTicketsResponse>> GetUserTicketsAsync(Guid userId);

    // Event
    Task<ApiResponse<EventResponse>> CreateEventAsync(CreateEventRequest request);
    Task<ApiResponse<List<EventResponse>>> GetAvailableEventsAsync();
    Task<ApiResponse<List<BookingLogResponse>>> GetAuditLogAsync(Guid eventId);
    
    // Ticket

    Task<ApiResponse<string>> BookTicketAsync(BookTicketRequest request);
    Task<ApiResponse<string>> TransferTicketAsync(TransferTicketRequest request);
    Task<ApiResponse<string>> CancelTicketAsync(CancelTicketRequest request);
}