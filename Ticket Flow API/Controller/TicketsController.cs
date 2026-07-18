using Microsoft.AspNetCore.Mvc;
using Ticket_Flow_API.DTOs.Requests;

namespace Ticket_Flow_API.Controllers
{
    [ApiController]
    [Route("api")]
    public class TicketController : ControllerBase
    {
        private readonly ITicketService _ticketService;
        
        public TicketController(ITicketService ticketService)
        {
            _ticketService = ticketService;
        }
        
        //USER
        //Register User
        [HttpPost("users/register")]
        public async Task<IActionResult> RegisterUser(RegisterUserRequest request)
        {
            var response = await _ticketService.RegisterUserAsync(request);
            if (!response.Success)
                return BadRequest(response);
            
            return Ok(response);
        }
        
        //Get User Ticket 
        [HttpGet("users/{userId}/tickets")]
        public async Task<IActionResult> GetUserTickets(Guid userId)
        {
            var response = await _ticketService.GetUserTicketsAsync(userId);
            if (!response.Success)
                return NotFound(response);

            return Ok(response);
        }

      
        // EVENT
        //Create Event

        [HttpPost("events/create")]
        public async Task<IActionResult> CreateEvent(CreateEventRequest request)
        {
            var response = await _ticketService.CreateEventAsync(request);

            if (!response.Success)
                return BadRequest(response);

            return Ok(response);
        }
        
        //Get Available Events
        [HttpGet("events/available")]
        public async Task<IActionResult> GetAvailableEvents()
        {
            var response = await _ticketService.GetAvailableEventsAsync();

            return Ok(response);
        }
        //Get Audit Log
        [HttpGet("events/{eventId}/audit-log")]
        public async Task<IActionResult> GetAuditLog(Guid eventId)
        {
            var response = await _ticketService.GetAuditLogAsync(eventId);

            if (!response.Success)
                return NotFound(response);

            return Ok(response);
        }
        
        // TICKET
        //Book Ticket
        [HttpPost("tickets/book")]
        public async Task<IActionResult> BookTicket(BookTicketRequest request)
        {
            var response = await _ticketService.BookTicketAsync(request);

            if (!response.Success)
                return BadRequest(response);

            return Ok(response);
        }
        
        //Transfer Ticket
        [HttpPost("tickets/transfer")]
        public async Task<IActionResult> TransferTicket(TransferTicketRequest request)
        {
            var response = await _ticketService.TransferTicketAsync(request);

            if (!response.Success)
                return BadRequest(response);

            return Ok(response);
        }
        
        //Cancel Ticket
        [HttpPost("tickets/cancel")]
        public async Task<IActionResult> CancelTicket(CancelTicketRequest request)
        {
            var response = await _ticketService.CancelTicketAsync(request);

            if (!response.Success)
                return BadRequest(response);

            return Ok(response);
        }
    }
}