using TestTask.Models.Entities;
using TestTask.Contracts.Tickets;
using TestTask.Contracts.Common;

namespace TestTask.Services.Interfaces
{
    public interface ITicketService
    {
        Task<PaginationResponse<SupportTicket>> GetPagesAsync(PaginationRequest request);

        Task<SupportTicket?> GetByIdAsync(Guid id);

        Task<SupportTicket> CreateAsync(CreateTicketRequest request);

        Task<bool> UpdateAsync(Guid id, UpdateTicketRequest request);

        Task<bool> DeleteAsync(Guid id);
    }
}