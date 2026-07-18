using Microsoft.EntityFrameworkCore;
using Ticket_Flow_API.Data;
using Ticket_Flow_API.DTOs.Requests;
using Ticket_Flow_API.DTOs.Responses;
using Ticket_Flow_API.Helper;
using Ticket_Flow_API.Model;
using Ticket_Flow_API.Repositories.Interfaces;

namespace TicketFlow.API.Services.Implementations
{
    public class TicketService : ITicketService
    {
        private readonly TicketFlowDbContext _context;
        private readonly IEmailService _emailService;
        private readonly ISmsService _smsService;
        private readonly ILogger<TicketService> _logger;


        public TicketService(
            TicketFlowDbContext context, IEmailService emailService,
            ISmsService smsService, ILogger<TicketService> logger)
        {
            _context = context;
            _emailService = emailService;
            _smsService = smsService;
            _logger = logger;
        }

        // REGISTER USER
        public async Task<ApiResponse<UserResponse>> RegisterUserAsync(RegisterUserRequest request)
        {
            try
            {
                _logger.LogInformation(
                    "Registering new user with email {Email}", request.Email);
                
                var emailExists = await _context.Users
                    .AnyAsync(x => x.Email == request.Email);
                
                if (emailExists)
                {
                    return ApiResponse<UserResponse>.FailureResponse("Email already exists");
                }

                var user = new User
                {
                    Id = Guid.NewGuid(),
                    FirstName = request.FirstName,
                    LastName = request.LastName,
                    Email = request.Email,
                    PhoneNumber = request.PhoneNumber,
                    Role = request.Role
                };
                await _context.Users.AddAsync(user);
                await _context.SaveChangesAsync();
                
                var response = new UserResponse
                {
                    UserId = user.Id,
                    FullName = $"{user.FirstName} {user.LastName}",
                    Email = user.Email,
                    PhoneNumber = user.PhoneNumber,
                    Role = user.Role.ToString()
                };
                return ApiResponse<UserResponse>
                    .SuccessResponse(response, "User registered successfully");
            }
            catch(Exception ex)
            {
                _logger.LogError(ex, ex.Message);
                return ApiResponse<UserResponse>.FailureResponse(ex.Message);
            }
        }

        // GET USER TICKET
        public async Task<ApiResponse<UserTicketsResponse>> GetUserTicketsAsync(Guid userId)
        {
            try
            {
                var user = await _context.Users
                    .Include(x => x.Tickets)
                    .ThenInclude(x => x.Event)
                    .FirstOrDefaultAsync(x => x.Id == userId);

                if (user == null)
                {
                    return ApiResponse<UserTicketsResponse>.FailureResponse("User not found");
                }

                var response = new UserTicketsResponse
                {
                    UserId = user.Id,
                    FullName = $"{user.FirstName} {user.LastName}",
                    Email = user.Email,
                    Tickets = user.Tickets
                        .Where(x => x.Status == TicketStatus.Active)
                        .Select(x => new TicketResponse
                        {
                            TicketId = x.Id,
                            EventName = x.Event.Name,
                            EventDate = x.Event.Date,
                            Status = x.Status.ToString(),
                            PurchasedAt = x.PurchasedAt
                        }).ToList()
                };

                return ApiResponse<UserTicketsResponse>.SuccessResponse(
                    response, "User tickets retrieved successfully");
            }

            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting user tickets");

                return ApiResponse<UserTicketsResponse>
                    .FailureResponse("Something went wrong");
            }
        }

        // CREATE EVENT
        public async Task<ApiResponse<EventResponse>> CreateEventAsync(CreateEventRequest request)
        {
            try
            {
                _logger.LogInformation("Creating Event: {EventName}", request.Name);

                var organizer = await _context.Users
                    .FirstOrDefaultAsync(x => x.Id == request.OrganizerId);

                if (organizer == null)
                {
                    return ApiResponse<EventResponse>.FailureResponse("Organizer not found.");
                }

                if (organizer.Role != UserRole.Organizer)
                {
                    return ApiResponse<EventResponse>.FailureResponse("Only Organizers can create events.");
                }

                var newEvent = new Event
                {
                    Id = Guid.NewGuid(),
                    Name = request.Name,
                    Date = request.Date,
                    TotalCapacity = request.TotalCapacity,
                    AvailableSeats = request.TotalCapacity,
                    TicketPrice = request.TicketPrice,
                    OrganizerId = request.OrganizerId
                };

                await _context.Events.AddAsync(newEvent);
                await _context.SaveChangesAsync();

                var response = new EventResponse
                {
                    EventId = newEvent.Id,
                    Name = newEvent.Name,
                    Date = newEvent.Date,
                    AvailableSeats = newEvent.AvailableSeats,
                    TicketPrice = newEvent.TicketPrice
                };

                return ApiResponse<EventResponse>.SuccessResponse(
                    response, "Event created successfully.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating event");

                return ApiResponse<EventResponse>.FailureResponse(
                    "An error occurred while creating the event.");
            }
        }

        public async Task<ApiResponse<List<EventResponse>>> GetAvailableEventsAsync()
        {
            try
            {
                var events = await _context.Events
                    .Where(x => x.AvailableSeats > 0 &&
                                x.Date > DateTime.UtcNow)
                    .ToListAsync();

                var response = events.Select(x => new EventResponse
                {
                    EventId = x.Id,
                    Name = x.Name,
                    Date = x.Date,
                    AvailableSeats = x.AvailableSeats,
                    TicketPrice = x.TicketPrice
                }).ToList();

                return ApiResponse<List<EventResponse>>.SuccessResponse(
                    response,
                    "Available events retrieved successfully.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving available events.");

                return ApiResponse<List<EventResponse>>.FailureResponse(
                    "An error occurred while retrieving events.");
            }
        }

        public async Task<ApiResponse<List<BookingLogResponse>>> GetAuditLogAsync(Guid eventId)
        {
            try
            {
                var auditLogs = await _context.BookingLogs
                    .Join(
                        _context.Tickets,
                        log => log.TicketId,
                        ticket => ticket.Id,
                        (log, ticket) => new { log, ticket }
                    )
                    .Where(x => x.ticket.EventId == eventId)
                    .OrderBy(x => x.log.DateCreated)
                    .Select(x => new BookingLogResponse
                    {
                        Action = x.log.Action,
                        Description = x.log.Description,
                        DateCreated = x.log.DateCreated
                    })
                    .ToListAsync();

                return ApiResponse<List<BookingLogResponse>>.SuccessResponse(
                    auditLogs,
                    "Audit log retrieved successfully.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving audit log.");

                return ApiResponse<List<BookingLogResponse>>.FailureResponse(
                    "An error occurred while retrieving the audit log.");
            }
        }

        //BOOK TICKET
        public async Task<ApiResponse<string>> BookTicketAsync(BookTicketRequest request)
    {
    try 
    {
        _logger.LogInformation("Booking ticket for User: {UserId}", request.UserId);

        // Check User
        var user = await _context.Users
            .FirstOrDefaultAsync(x => x.Id == request.UserId);

        if (user == null)
        {
            return ApiResponse<string>.FailureResponse(
                "User not found.");
        }
        
        // Check Event
        var eventDetails = await _context.Events
            .FirstOrDefaultAsync(x => x.Id == request.EventId);

        if (eventDetails == null)
        {
            return ApiResponse<string>.FailureResponse("Event not found.");
        }
        
        // Check Seats
        if (eventDetails.AvailableSeats < request.Quantity)
        {
            return ApiResponse<string>.FailureResponse("Not enough seats available.");
        }
        
        // Reduce Available Seats
        eventDetails.AvailableSeats -= request.Quantity;

        // Store created tickets
        var createdTickets = new List<Ticket>();
        
        // Create Tickets
        for (int i = 0; i < request.Quantity; i++)
        {
            var ticket = new Ticket
            {
                Id = Guid.NewGuid(),
                UserId = user.Id,
                EventId = eventDetails.Id,
                Status = TicketStatus.Active,
                PurchasedAt = DateTime.UtcNow
            };
            
            createdTickets.Add(ticket);
            
            await _context.Tickets.AddAsync(ticket);

            // Booking Log
            var bookingLog = new BookingLog
            {
                Id = Guid.NewGuid(),
                TicketId = ticket.Id,
                Action = "Booking",
                Description = $"Ticket booked for {eventDetails.Name}",
                DateCreated = DateTime.UtcNow
            };
            
            await _context.BookingLogs.AddAsync(bookingLog);
        }

        // Save database changes
        await _context.SaveChangesAsync();

        // Send Email Notification
        try
        {
            await _emailService.SendBookingEmailAsync(
                user.Email, user.FirstName, eventDetails.Name);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex,
                "Booking email failed for {Email}", user.Email);
        }

        // Send SMS Notification
        try
        {
            await _smsService.SendBookingSmsAsync(user.PhoneNumber, eventDetails.Name);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex,
                "Booking SMS failed for {Phone}", user.PhoneNumber);
        }

        _logger.LogInformation(
            "Ticket booked successfully for User {UserId}", user.Id);
        
        return ApiResponse<string>.SuccessResponse(
            "Success", "Ticket booked successfully.");
    }
    catch (Exception ex)
    {
        _logger.LogError(
            ex, "Error occurred while booking ticket");
        
        return ApiResponse<string>.FailureResponse(ex.Message);
    }
}

        //TRANSFER TICKET
      public async Task<ApiResponse<string>> TransferTicketAsync(TransferTicketRequest request)
{
    try
    {
        _logger.LogInformation("Transferring Ticket: {TicketId}", request.TicketId);

        // Check if Ticket exists
        var ticket = await _context.Tickets
            .Include(t => t.Event)
            .Include(t => t.User)
            .FirstOrDefaultAsync(t => t.Id == request.TicketId);

        if (ticket == null)
        {
            return ApiResponse<string>.FailureResponse("Ticket not found.");
        }

        // Verify Ownership
        if (ticket.UserId != request.FromUserId)
        {
            return ApiResponse<string>.FailureResponse(
                "Unauthorized. You do not own this ticket.");
        }
        
        // Check Status
        if (ticket.Status != TicketStatus.Active)
        {
            return ApiResponse<string>.FailureResponse(
                "Cancelled tickets cannot be transferred.");
        }

        // Find New Owner
        var newOwner = await _context.Users
            .FirstOrDefaultAsync(u => u.Email == request.ToUserEmail);

        if (newOwner == null)
        {
            return ApiResponse<string>.FailureResponse("Recipient not found.");
        }

        // Prevent transferring to yourself
        if (newOwner.Id == request.FromUserId)
        {
            return ApiResponse<string>.FailureResponse(
                "You cannot transfer a ticket to yourself.");
        }
        
        // Change Ticket Owner
        ticket.UserId = newOwner.Id;

        // Create Audit Log
        var bookingLog = new BookingLog
        {
            Id = Guid.NewGuid(),
            TicketId = ticket.Id,
            Action = "Transfer",
            Description =
                $"Ticket transferred from {ticket.User.Email} to {newOwner.Email}",
            DateCreated = DateTime.UtcNow
        };
        
        await _context.BookingLogs.AddAsync(bookingLog);
        await _context.SaveChangesAsync();

        // Send Email Notification
        try
        {
            await _emailService.SendTransferEmailAsync(newOwner.Email, newOwner.FirstName, 
                ticket.Event.Name);
        }
        catch(Exception ex)
        {
            _logger.LogError(ex, "Transfer email failed.");
        }

        // Send SMS Notification
        try
        {
            await _smsService.SendTransferSmsAsync(
                newOwner.PhoneNumber, ticket.Event.Name);
        }
        catch(Exception ex)
        {
            _logger.LogError(ex, "Transfer SMS failed.");
        }

        _logger.LogInformation(
            "Ticket {TicketId} transferred successfully.", ticket.Id);
        
        return ApiResponse<string>.SuccessResponse(
            "Success", "Ticket transferred successfully.");
    }
    catch(Exception ex)
    {
        _logger.LogError(ex, "Error transferring ticket.");

        return ApiResponse<string>.FailureResponse(ex.Message);
    }
}
      
        //CANCEL TICKET
        public async Task<ApiResponse<string>> CancelTicketAsync(CancelTicketRequest request)
        {
            try
            {
                _logger.LogInformation("Cancelling Ticket: {TicketId}", request.TicketId);

                var ticket = await _context.Tickets
                    .Include(t => t.Event)
                    .FirstOrDefaultAsync(t => t.Id == request.TicketId);

                if (ticket == null)
                {
                    return ApiResponse<string>.FailureResponse("Ticket not found.");
                }

                // Verify Owner
                if (ticket.UserId != request.UserId)
                {
                    return ApiResponse<string>.FailureResponse("Unauthorized.");
                }

                // Check Status
                if (ticket.Status != TicketStatus.Active)
                {
                    return ApiResponse<string>.FailureResponse("Ticket has already been cancelled.");
                }

                // Cancel Ticket
                ticket.Status = TicketStatus.Cancelled;

                // Increase Available Seats
                ticket.Event.AvailableSeats++;

                // Booking Log
                var bookingLog = new BookingLog
                {
                    Id = Guid.NewGuid(),
                    TicketId = ticket.Id,
                    Action = "Cancellation",
                    Description = "Ticket cancelled.",
                    DateCreated = DateTime.UtcNow
                };

                await _context.BookingLogs.AddAsync(bookingLog);

                await _context.SaveChangesAsync();

                _logger.LogInformation("Ticket cancelled successfully.");

                return ApiResponse<string>.SuccessResponse(
                    "Success",
                    "Ticket cancelled successfully.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error cancelling ticket.");

                return ApiResponse<string>.FailureResponse(
                    "An error occurred while cancelling the ticket.");
            }
        }
    }
}