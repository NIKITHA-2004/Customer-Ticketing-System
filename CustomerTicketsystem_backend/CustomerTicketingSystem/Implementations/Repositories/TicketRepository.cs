using CustomerTicketingSystem.Context;
using CustomerTicketingSystem.Implementations.Interfaces;
using CustomerTicketingSystem.Models;
using Microsoft.EntityFrameworkCore;


namespace CustomerTicketingSystem.Implementations.Repositories
{
    public class TicketRepository : ITicketRepository
    {
        private readonly ApplicationDBContext _context;

        public TicketRepository(ApplicationDBContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Ticket>> GetAllTicketsAsync()
        {
           return await _context.Tickets.Include(t => t.Creator)
                                  .Include(t => t.Assignee)
                                  .ToListAsync();

        }

        //public async Task<IEnumerable<Ticket>> GetTicketsByUserIdAsync(int userId)
        //{
        //   return await _context.Tickets.Where(t => t.CreatedBy == userId).ToListAsync();
        //}
        public async Task<IEnumerable<Ticket>> GetTicketsByUserIdAsync(int userId)
        {
            return await _context.Tickets
                .Where(t => t.CreatedBy == userId)
                .OrderByDescending(t => t.CreatedDate)
                .ToListAsync();
        }


        public async Task<Ticket?> GetTicketByIdAsync(int id)
        {
            return await _context.Tickets
                .Include(t => t.Creator)
                .Include(t => t.Assignee)
                .Include(t => t.Comments)
                .ThenInclude(c => c.User)
                .FirstOrDefaultAsync(t => t.TicketId == id);
        }


        public async Task AddTicketAsync(Ticket ticket)
        {
            await _context.Tickets.AddAsync(ticket);
        }
         

        public async Task UpdateTicketAsync(Ticket ticket)
        {
            _context.Tickets.Update(ticket);
        }

        public async Task DeleteTicketAsync(int id)
        {
            var ticket = await _context.Tickets.FindAsync(id);
            if (ticket != null)
                _context.Tickets.Remove(ticket);
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
