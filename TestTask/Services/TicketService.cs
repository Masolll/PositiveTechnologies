using TestTask.Contracts.Dtos;
using TestTask.Contracts.Events;
using TestTask.Data.Repositories.Interfaces;
using TestTask.Models.Entities;
using TestTask.Models.Enums;
using TestTask.Services.Interfaces;

namespace TestTask.Services
{
    public class TicketService : ITicketService
    {
        private readonly ITicketRepository _ticketRepository;
        private readonly ITicketNotifier _notifier;

        public TicketService(ITicketRepository ticketRepository, ITicketNotifier notifier)
        {
            _ticketRepository = ticketRepository;
            _notifier = notifier;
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

        public async Task<SupportTicket> CreateAsync(CreateTicketRequest request) 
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
            var resultTicket = await _ticketRepository.CreateAsync(newTicket);
            var notification = new TicketChangedEvent
            {
                TicketId = resultTicket.Id,
                ChangeType = TicketChangeType.Created,
                OccurredAt = DateTimeOffset.UtcNow,
            };
            await _notifier.NotifyAsync(notification);

            return resultTicket;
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
            var isSuccess = await _ticketRepository.UpdateAsync(updatedTicket);
            if (isSuccess)
            {
                var notification = new TicketChangedEvent
                {
                    TicketId = updatedTicket.Id,
                    ChangeType = TicketChangeType.Updated,
                    OccurredAt = DateTimeOffset.UtcNow
                };
                await _notifier.NotifyAsync(notification);
            }
            return isSuccess;
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var isSuccess = await _ticketRepository.DeleteAsync(id);
            if (isSuccess)
            {
                var notification = new TicketChangedEvent
                {
                    TicketId = id,
                    ChangeType = TicketChangeType.Deleted,
                    OccurredAt = DateTimeOffset.UtcNow
                };
                await _notifier.NotifyAsync(notification);
            }
            return isSuccess;
        }
    }
}
