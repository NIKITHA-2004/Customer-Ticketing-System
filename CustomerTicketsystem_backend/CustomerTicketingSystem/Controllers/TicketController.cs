using System.Security.Claims;
using AutoMapper;
using CustomerTicketingSystem.Authentication;
using CustomerTicketingSystem.Context;
using CustomerTicketingSystem.DTOs.TicketDto;
using CustomerTicketingSystem.DTOs.TicketDtos;
using CustomerTicketingSystem.Implementations.Interfaces;
using CustomerTicketingSystem.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace CustomerTicketingSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class TicketController : ControllerBase
    {
        private readonly ITicketRepository _ticketRepo;
        private readonly IMapper _mapper;
        private readonly ApplicationDBContext _context;
        private readonly ILogger<TicketController> _logger;

        public TicketController(ITicketRepository ticketRepo, IMapper mapper, ApplicationDBContext context, ILogger<TicketController> logger)
        {
            _ticketRepo = ticketRepo;
            _mapper = mapper;
            _context = context;
            _logger = logger;
        }

        // Customer creates ticket
        [HttpPost]
        [Authorize(Roles = "Customer")]
        public async Task<IActionResult> CreateTicket([FromBody] CreateTicketDto dto)
        {
            try
            {
                var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

                var ticket = new Ticket
                {
                    Title = dto.Title,
                    Description = dto.Description,
                    Priority = dto.Priority,
                    CreatedBy = userId,
                    Status = "New",
                    CreatedDate = DateTime.UtcNow
                };

                await _ticketRepo.AddTicketAsync(ticket);
                await _ticketRepo.SaveChangesAsync();
                _logger.LogInformation(
                    "Ticket created successfully. Title: {Title}, Priority: {Priority}, CreatedBy: {UserId}, CreatedAt: {CreatedDate}"
                );

                return Ok(new { message = "Ticket created successfully." });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating ticket for user.");
                return StatusCode(500, new { message = "An error occurred while creating the ticket." });
            }
        }

        // Admin or Agent: get all tickets
        [HttpGet]
        [Authorize(Roles = "Admin,Agent")]
        public async Task<IActionResult> GetAllTickets()
        {
            try
            {
                var tickets = await _ticketRepo.GetAllTicketsAsync();
                var ticketDtos = _mapper.Map<IEnumerable<TicketDto>>(tickets);
                return Ok(ticketDtos);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving all tickets.");
                return StatusCode(500, new { message = "An error occurred while fetching tickets." });
            }
        }
        // Customer: get tickets created by themselves
        [HttpGet("user")]
        [Authorize(Roles = "Customer")]
        public async Task<IActionResult> GetTicketsByUser()
        {
            try
            {
                var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

                var tickets = await _ticketRepo.GetTicketsByUserIdAsync(userId);
                if (tickets == null || !tickets.Any())
                    return Ok(new List<TicketDto>()); 


                var ticketDtos = _mapper.Map<IEnumerable<TicketDto>>(tickets);
                return Ok(ticketDtos);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving tickets for user.");
                return StatusCode(500, new { message = "An error occurred while fetching user tickets." });
            }
        }

        // Customer or Agent or Admin: get single ticket by id
        [HttpGet("{id}")]
        public async Task<IActionResult> GetTicketById(int id)
        {
            try
            {
                var ticket = await _ticketRepo.GetTicketByIdAsync(id);
                if (ticket == null)
                    return NotFound(new { message = "Ticket not found." });

                var dto = _mapper.Map<TicketDto>(ticket);
                return Ok(dto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving ticket with ID {TicketId}", id);
                return StatusCode(500, new { message = "An error occurred while retrieving the ticket." });
            }
        }

        // Admin assigns ticket to agent
        [HttpPut("{ticketId}/assign/{userId}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> AssignTicket(int ticketId, int userId)
        {
            try
            {
                // Check if the ticket exists
                var ticket = await _ticketRepo.GetTicketByIdAsync(ticketId);
                if (ticket == null)
                    return NotFound(new { message = "Ticket not found." });

                // Check if user exists in your User table
                var user = await _context.Users.FindAsync(userId);
                if (user == null)
                    return NotFound(new { message = $"User with ID {userId} not found." });

                // Ensure user is an agent
                if (user.Role != "Agent")
                    return BadRequest(new { message = $"User ID {userId} is not an agent." });

                ticket.AssignedTo = userId;
                ticket.AssignedDate = DateTime.UtcNow;
                ticket.Status = "Assigned";

                await _ticketRepo.UpdateTicketAsync(ticket);
                await _ticketRepo.SaveChangesAsync();

                return Ok(new
                {
                    message = $"Ticket assigned successfully to Agent (User ID {userId}).",
                    assignedTo = user.Name,
                    assignedDate = ticket.AssignedDate
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error assigning ticket {TicketId} to user {UserId}", ticketId, userId);
                return StatusCode(500, new { message = "An error occurred while assigning the ticket." });
            }
        }

        // Agent updates status
        [HttpPut("{ticketId}/status")]
        [Authorize(Roles = "Agent,Admin")]
        public async Task<IActionResult> UpdateStatus(int ticketId, [FromBody] UpdateTicketStatusDto dto)
        {
            try
            {
                var ticket = await _ticketRepo.GetTicketByIdAsync(ticketId);
                if (ticket == null)
                    return NotFound(new { message = "Ticket not found." });

                ticket.Status = dto.Status;

                await _ticketRepo.UpdateTicketAsync(ticket);
                await _ticketRepo.SaveChangesAsync();

                return Ok(new { message = "Ticket status updated successfully." });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating status for ticket {TicketId}", ticketId);
                return StatusCode(500, new { message = "An error occurred while updating ticket status." });
            }
        }

        // Customer closes ticket
        [HttpPut("{ticketId}/close")]
        [Authorize(Roles = "Customer")]
        public async Task<IActionResult> CloseTicket(int ticketId)
        {
            try
            {
                var ticket = await _ticketRepo.GetTicketByIdAsync(ticketId);
                if (ticket == null)
                    return NotFound(new { message = "Ticket not found." });

                ticket.Status = "Closed";
                await _ticketRepo.UpdateTicketAsync(ticket);
                await _ticketRepo.SaveChangesAsync();

                return Ok(new { message = "Ticket closed successfully." });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error closing ticket {TicketId}", ticketId);
                return StatusCode(500, new { message = "An error occurred while closing the ticket." });
            }
        }

        // Admin deletes ticket
        [HttpDelete("{ticketId}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteTicket(int ticketId)
        {
            try
            {
                await _ticketRepo.DeleteTicketAsync(ticketId);
                await _ticketRepo.SaveChangesAsync();

                return Ok(new { message = "Ticket deleted successfully." });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting ticket {TicketId}", ticketId);
                return StatusCode(500, new { message = "An error occurred while deleting the ticket." });
            }
        }
    }
}
