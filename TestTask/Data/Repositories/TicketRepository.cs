using TestTask.Contracts.Tickets;
using TestTask.Data.Repositories.Interfaces;
using TestTask.Models.Entities;

namespace TestTask.Data.Repositories
{
    public class TicketRepository : ITicketRepository
    {
        public Task<IEnumerable<SupportTicket>> GetAllAsync()
        {
            throw new NotImplementedException();
        }

        public Task<SupportTicket?> GetByIdAsync(Guid id)
        {
            throw new NotImplementedException();
        }

        public Task<SupportTicket> CreateAsync(SupportTicket ticket)
        {
            throw new NotImplementedException();
        }

        public Task<bool> UpdateAsync(SupportTicket ticket)
        {
            throw new NotImplementedException();
        }

        public Task<bool> DeleteAsync(Guid id)
        {
            throw new NotImplementedException();
        }
    }
}
