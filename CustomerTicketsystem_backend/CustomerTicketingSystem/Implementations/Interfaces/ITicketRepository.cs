using CustomerTicketingSystem.Models;

namespace CustomerTicketingSystem.Implementations.Interfaces
{
    public interface ITicketRepository
    {
        Task<IEnumerable<Ticket>> GetAllTicketsAsync();
        Task<IEnumerable<Ticket>> GetTicketsByUserIdAsync(int userId);
        //Task<IEnumerable<Ticket>> GetTicketsByUserIdAsync(int userId);

        Task<Ticket?> GetTicketByIdAsync(int id);
        Task AddTicketAsync(Ticket ticket);
        Task UpdateTicketAsync(Ticket ticket);
        Task DeleteTicketAsync(int id);
        Task SaveChangesAsync();
    }
}
