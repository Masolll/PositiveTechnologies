using Microsoft.EntityFrameworkCore;
using TestTask.Data.Repositories.Interfaces;
using TestTask.Models.Entities;

namespace TestTask.Data.Repositories
{
    public class TicketRepository : ITicketRepository
    {
        private readonly ApplicationContext _context;

        public TicketRepository(ApplicationContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<SupportTicket>> GetAllAsync()
        {
            return await _context.Tickets
                .AsNoTracking()
                .OrderBy(t => t.Id)
                .ToListAsync();
        }

        public async Task<(IEnumerable<SupportTicket> Items, int TotalCount)> GetPagesAsync(int page, int pageSize)
        {
            var query = _context.Tickets
                .AsNoTracking()
                .OrderBy(t => t.Id);

            var totalCount = await query.CountAsync();

            var items = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (items, totalCount);
        }

        public async Task<SupportTicket?> GetByIdAsync(Guid id)
        {
            return await _context.Tickets
                .AsNoTracking()
                .FirstOrDefaultAsync(t => t.Id == id);
        }

        public async Task<SupportTicket> CreateAsync(SupportTicket ticket)
        {
            await _context.Tickets.AddAsync(ticket);
            await _context.SaveChangesAsync();

            return ticket;
        }

        public async Task<bool> UpdateAsync(SupportTicket ticket)
        {
            var existingTicket = await _context.Tickets
                .FirstOrDefaultAsync(t => t.Id == ticket.Id);

            if (existingTicket == null)
                return false;

            _context.Entry(existingTicket).CurrentValues.SetValues(ticket);

            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var ticket = await _context.Tickets
                .FirstOrDefaultAsync(t => t.Id == id);

            if (ticket == null)
                return false;

            _context.Tickets.Remove(ticket);

            await _context.SaveChangesAsync();

            return true;
        }
    }
}