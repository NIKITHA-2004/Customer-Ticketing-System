using CustomerTicketingSystem.Models;

namespace CustomerTicketingSystem.Implementations.Interfaces
{
    public interface ICommentRepository
    {
        Task<IEnumerable<Comment>> GetCommentsByTicketIdAsync(int ticketId);
        Task AddCommentAsync(Comment comment);
        Task<Comment?> GetCommentByIdAsync(int commentId);
        Task<bool> UpdateCommentAsync(Comment comment);
        Task<bool> DeleteCommentAsync(Comment comment);
        Task SaveChangesAsync();
    }
}
