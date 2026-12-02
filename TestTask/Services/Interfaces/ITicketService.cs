using TestTask.Models.Entities;
using TestTask.Contracts.Tickets;

namespace TestTask.Services.Interfaces
{
    public interface ITicketService
    {
        Task<IEnumerable<SupportTicket>> GetAllAsync();

        Task<SupportTicket?> GetByIdAsync(Guid id);

        Task<SupportTicket> CreateAsync(CreateTicketRequest request);

        Task<bool> UpdateAsync(Guid id, UpdateTicketRequest request);

        Task<bool> DeleteAsync(Guid id);
    }
}