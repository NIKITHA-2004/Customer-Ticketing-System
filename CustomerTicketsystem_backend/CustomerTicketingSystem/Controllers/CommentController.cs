using System.Security.Claims;
using AutoMapper;
using CustomerTicketingSystem.DTOs.CommentDto;
using CustomerTicketingSystem.DTOs.CommentDtos;
using CustomerTicketingSystem.Implementations.Interfaces;
using CustomerTicketingSystem.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CustomerTicketingSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class CommentController : ControllerBase
    {
        private readonly ICommentRepository _commentRepo;
        private readonly IMapper _mapper;
        private readonly ILogger<CommentController> _logger;

        public CommentController(ICommentRepository commentRepo, IMapper mapper, ILogger<CommentController> logger)
        {
            _commentRepo = commentRepo;
            _mapper = mapper;
            _logger = logger;
        }

        [HttpPost]
        [Authorize(Roles = "Agent,Admin,Customer")]
        public async Task<IActionResult> AddComment([FromBody] CreateCommentDto dto)
        {
            try
            {
                var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
                var userRole = User.FindFirstValue(ClaimTypes.Role)!;

                var comment = new Comment
                {
                    TicketId = dto.TicketId,
                    UserId = userId,
                    Message = dto.Message,
                    CreatedDate = DateTime.UtcNow
                };

                await _commentRepo.AddCommentAsync(comment);
                await _commentRepo.SaveChangesAsync();

                return Ok(new
                {
                    message = "Comment added successfully.",
                    addedBy = userRole,
                    createdAt = comment.CreatedDate
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error adding comment for TicketId {TicketId}", dto.TicketId);
                return StatusCode(500, new { message = "An error occurred while adding the comment." });
            }
        }


        [HttpGet("{ticketId}")]
        public async Task<IActionResult> GetComments(int ticketId)
        {
            try
            {
                var comments = await _commentRepo.GetCommentsByTicketIdAsync(ticketId);

                if (!comments.Any())
                    return NotFound(new { message = "No comments found for this ticket." });

                var dto = _mapper.Map<IEnumerable<CommentDto>>(comments);
                return Ok(dto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving comments for TicketId {TicketId}", ticketId);
                return StatusCode(500, new { message = "An error occurred while retrieving comments." });
            }
        }

        [HttpPut("{commentId}")]
        [Authorize(Roles = "Agent,Admin")]
        public async Task<IActionResult> UpdateComment(int commentId, [FromBody] UpdateCommentDto dto)
        {
            try
            {
                var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
                var userRole = User.FindFirstValue(ClaimTypes.Role)!;

                var comment = await _commentRepo.GetCommentByIdAsync(commentId);
                if (comment == null)
                    return NotFound(new { message = "Comment not found." });

                if (comment.UserId != userId && userRole != "Admin")
                    return Forbid("You are not authorized to edit this comment.");

                comment.Message = dto.Message;
                comment.CreatedDate = DateTime.UtcNow;

                var updated = await _commentRepo.UpdateCommentAsync(comment);
                if (!updated)
                    return BadRequest(new { message = "Failed to update comment." });

                return Ok(new { message = "Comment updated successfully." });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating comment {CommentId}", commentId);
                return StatusCode(500, new { message = "An error occurred while updating the comment." });
            }
        }


        [HttpDelete("{commentId}")]
        [Authorize(Roles = "Admin,Agent")]
        public async Task<IActionResult> DeleteComment(int commentId)
        {
            try
            {
                var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
                var userRole = User.FindFirstValue(ClaimTypes.Role)!;

                var comment = await _commentRepo.GetCommentByIdAsync(commentId);
                if (comment == null)
                    return NotFound(new { message = "Comment not found." });

                if (comment.UserId != userId && userRole != "Admin")
                    return Forbid("You are not authorized to delete this comment.");

                var deleted = await _commentRepo.DeleteCommentAsync(comment);
                if (!deleted)
                    return BadRequest(new { message = "Failed to delete comment." });

                return Ok(new { message = "Comment deleted successfully." });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting comment {CommentId}", commentId);
                return StatusCode(500, new { message = "An error occurred while deleting the comment." });
            }
        }

    }
}
