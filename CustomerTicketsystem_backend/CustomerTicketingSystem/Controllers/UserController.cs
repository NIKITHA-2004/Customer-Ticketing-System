using CustomerTicketingSystem.Implementations.Interfaces;
using CustomerTicketingSystem.DTOs.UserDto;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CustomerTicketingSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
   
    public class UserController : ControllerBase
    {
        private readonly IUserRepository _userRepository;
        private readonly ILogger<UserController> _logger;

        public UserController(IUserRepository userRepository, ILogger<UserController> logger)
        {
            _userRepository = userRepository;
            _logger = logger;
        }

        // ✅ Get all users
        [HttpGet]
        public async Task<IActionResult> GetAllUsers()
        {
            try
            {
                _logger.LogInformation("Fetching all users");

                var users = await _userRepository.GetAllUsersAsync();

                var result = users.Select(u => new
                {
                    u.UserId,
                    u.Name,
                    u.Email,
                    u.Role,
                    u.IsActive
                });

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while fetching all users");
                return StatusCode(500, new { Message = "An error occurred while retrieving users." });
            }
        }

        // 
        [HttpPut("{id}/status")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateUserStatus(int id, [FromBody] UpdateUserDto dto)
        {
            try
            {
                _logger.LogInformation("Updating status for user {UserId}", id);

                var user = await _userRepository.GetUserByIdAsync(id);
                if (user == null)
                {
                    _logger.LogWarning("User {UserId} not found", id);
                    return NotFound(new { Message = "User not found" });
                }

                user.IsActive = dto.IsActive;

                await _userRepository.UpdateUserAsync(user);
                await _userRepository.SaveChangesAsync();

                _logger.LogInformation("User {UserId} active status set to {IsActive}", id, dto.IsActive);

                return Ok(new { Message = "User status updated successfully" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating status for user {UserId}", id);
                return StatusCode(500, new { Message = "An error occurred while updating user status." });
            }
        }
    }
}
