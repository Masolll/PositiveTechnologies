using Microsoft.AspNetCore.Http.Features;
using TestTask.Contracts.Common;
using TestTask.Contracts.Tickets;
using TestTask.Data.Repositories.Interfaces;
using TestTask.Models.Entities;
using TestTask.Models.Enums;
using TestTask.Services.Interfaces;

namespace TestTask.Services
{
    public class TicketService : ITicketService
    {
        private readonly ITicketRepository _ticketRepository;

        public TicketService(ITicketRepository ticketRepository)
        {
            _ticketRepository = ticketRepository;
        }

        public async Task<PaginationResponse<SupportTicket>> GetPagesAsync(PaginationRequest request)
        {
            var (items, totalCount) = await _ticketRepository
                .GetPagesAsync(request.Page, request.PageSize);

            return new PaginationResponse<SupportTicket>
            {
                Items = items,
                Page = request.Page,
                PageSize = request.PageSize,
                TotalCount = totalCount
            };
        }

        public Task<SupportTicket?> GetByIdAsync(Guid id)
        {
            return _ticketRepository.GetByIdAsync(id);
        }

        public Task<SupportTicket> CreateAsync(CreateTicketRequest request) 
        {
            var newTicket = new SupportTicket
            {
                Id = Guid.NewGuid(),
                Priority = request.Priority,
                EstimatedCost = request.EstimatedCost,
                Rating = null, //обратная связь неизвестна на момент создания
                ExternalCode = request.ExternalCode,
                AttachmentCount = request.AttachmentCount,
                Description = request.Description,
                ContactEmail = request.ContactEmail,
                CreatedAt = DateTimeOffset.UtcNow, //текущее дата и время
                EstimatedDuration = request.EstimatedDuration,
                StartDate = null, //дата начала работы неизвестна на момент создания
                PlannedDate = request.PlannedDate,
                IsActive = true, //по умолчанию активен
                Status = TicketStatus.New, //по умолчанию новый
                Category = request.Category,
                Tags = request.Tags,
                AttachmentIds = request.AttachmentIds,
                Metadata = request.Metadata,
                AllowedIpAddresses = request.AllowedIpAddresses,
                DivisionCode = request.DivisionCode
            };
            return _ticketRepository.CreateAsync(newTicket);
        }

        public async Task<bool> UpdateAsync(Guid id, UpdateTicketRequest request)
        {
            var oldTicket = await _ticketRepository.GetByIdAsync(id);
            if (oldTicket == null)
            {
                return false;
            }
            var updatedTicket = new SupportTicket
            {
                Id = id,
                Priority = request.Priority,
                EstimatedCost = request.EstimatedCost,
                Rating = request.Rating,
                ExternalCode = request.ExternalCode,
                AttachmentCount = request.AttachmentCount,
                Description = request.Description,
                ContactEmail = request.ContactEmail,
                CreatedAt = oldTicket.CreatedAt, //не меняю дату создания
                EstimatedDuration = request.EstimatedDuration,
                StartDate = request.StartDate,
                PlannedDate = request.PlannedDate,
                IsActive = request.IsActive,
                Status = request.Status,
                Category = request.Category,
                Tags = request.Tags,
                AttachmentIds = request.AttachmentIds,
                Metadata = request.Metadata,
                AllowedIpAddresses = request.AllowedIpAddresses,
                DivisionCode = request.DivisionCode
            };
            return await _ticketRepository.UpdateAsync(updatedTicket);
        }

        public Task<bool> DeleteAsync(Guid id)
        {
            return _ticketRepository.DeleteAsync(id);
        }
    }
}
