using TestTask.Contracts.Tickets;
using TestTask.Models.Entities;
using TestTask.Services.Interfaces;

namespace TestTask.Services
{
    public class TicketService : ITicketService
    {
        public Task<IEnumerable<SupportTicket>> GetAllAsync()
        {
            throw new NotImplementedException();
        }

        public Task<SupportTicket?> GetByIdAsync(Guid id)
        {
            throw new NotImplementedException();
        }

        public Task<SupportTicket> CreateAsync(CreateTicketRequest request)
        {
            throw new NotImplementedException();
        }

        public Task<bool> UpdateAsync(Guid id, UpdateTicketRequest request)
        {
            throw new NotImplementedException();
        }

        public Task<bool> DeleteAsync(Guid id)
        {
            throw new NotImplementedException();
        }
    }
}
