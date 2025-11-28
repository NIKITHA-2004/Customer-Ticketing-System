using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using CustomerTicketingSystem.Authentication;
using CustomerTicketingSystem.Context;
using CustomerTicketingSystem.DTOs.UserDto;
using CustomerTicketingSystem.Helpers;
using CustomerTicketingSystem.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace CustomerTicketingSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly ApplicationDBContext _context;
        private readonly IConfiguration _configuration;
        private readonly ILogger<AuthController> _logger;
        private readonly UserManager<ApplicationUser> _userManager; 
        private readonly RoleManager<IdentityRole> _roleManager;   

        public AuthController(
            ApplicationDBContext context,
            IConfiguration configuration,
            ILogger<AuthController> logger,
            UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole> roleManager)
        {
            _context = context;
            _configuration = configuration;
            _logger = logger;
            _userManager = userManager;
            _roleManager = roleManager;
        }

        //register
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterModel model)
        {
            _logger.LogInformation("Register attempt for user: {Email}", model.Email);

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var existingIdentityUser = await _userManager.FindByEmailAsync(model.Email);
            if (existingIdentityUser != null)
                return BadRequest(new { Status = "Error", Message = "User already exists!" });

            // Creating the Identity user
            var identityUser = new ApplicationUser
            {
                UserName = model.Email,
                Email = model.Email,
                EmailConfirmed = true
            };

            var identityResult = await _userManager.CreateAsync(identityUser, model.Password);
            if (!identityResult.Succeeded)
            {
                var errors = identityResult.Errors.Select(e => e.Description);
                return BadRequest(new { Status = "Error", Message = "Failed to create user", Errors = errors });
            }

            //to ensure the role exists in Identity
            if (!await _roleManager.RoleExistsAsync(model.Role))
                await _roleManager.CreateAsync(new IdentityRole(model.Role));

            // Assign role to user
            await _userManager.AddToRoleAsync(identityUser, model.Role);

            // Add to your custom Users table
            var user = new User
            {
                Name = model.Name,
                Email = model.Email,
                PasswordHash = identityUser.PasswordHash,
                Role = model.Role,
                IdentityUserId = identityUser.Id,
                IsActive = true
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            _logger.LogInformation("User {Email} registered successfully with role {Role}", model.Email, model.Role);

            return Ok( new { 
                Status = "Success", 
                Message = "User registered successfully" 
            });
        }

        //login
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginModel model)
        {
            _logger.LogInformation("Login attempt for email: {Email}", model.Email);

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var identityUser = await _userManager.FindByEmailAsync(model.Email);
            if (identityUser == null)
            {
                _logger.LogWarning("Login failed: user not found {Email}", model.Email);
                return Unauthorized(new { Message = "User not found.Invalid credentials" });
            }

            var isPasswordValid = await _userManager.CheckPasswordAsync(identityUser, model.Password);
            if (!isPasswordValid)
            {
                _logger.LogWarning("Login failed: invalid password {Email}", model.Email);
                return Unauthorized(new { Message = "Passowrd is incorrect.Please enter correct password." });
            }

            var user = await _context.Users.FirstOrDefaultAsync(u => u.IdentityUserId == identityUser.Id);
            if (user == null)
                return Unauthorized(new { Message = "User profile not found" });

            var userRoles = await _userManager.GetRolesAsync(identityUser);
            var token = GenerateJwtToken(identityUser, user, userRoles.FirstOrDefault());

            _logger.LogInformation("Login successful for {Email}", model.Email);

            return Ok(new
            {
                token,
                username = user.Name,
                roles = user.Role,
                expires = DateTime.UtcNow.AddHours(3)
            });
        }

        //to generate tokens
        private string GenerateJwtToken(ApplicationUser identityUser, User user, string role)
        {
            var claims = new List<Claim>
            {
                // Custom User Table ID (integer)
                new Claim("UserId", user.UserId.ToString()),

                // Keep Identity ID too (for reference, but not used for DB)
                new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),

                new Claim(ClaimTypes.Email, identityUser.Email ?? ""),
                new Claim(ClaimTypes.Name, user.Name ?? ""),
                new Claim(ClaimTypes.Role, role ?? "Customer")
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["JWT:Secret"]!));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _configuration["JWT:ValidIssuer"],
                audience: _configuration["JWT:ValidAudience"],
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(30),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }


    }
}
