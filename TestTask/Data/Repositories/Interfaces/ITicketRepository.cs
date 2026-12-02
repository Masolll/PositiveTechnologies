using TestTask.Models.Entities;

namespace TestTask.Data.Repositories.Interfaces
{
    public interface ITicketRepository
    {
        Task<IEnumerable<SupportTicket>> GetAllAsync();

        Task<SupportTicket?> GetByIdAsync(Guid id);

        Task<SupportTicket> CreateAsync(SupportTicket ticket);

        Task<bool> UpdateAsync(SupportTicket ticket);

        Task<bool> DeleteAsync(Guid id);
    }
}
