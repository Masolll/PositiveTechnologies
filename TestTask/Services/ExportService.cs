using TestTask.Contracts.Dtos;
using TestTask.Data.Repositories.Interfaces;
using TestTask.Services.Interfaces;

namespace TestTask.Services
{
    public class ExportService : IExportService
    {
        private readonly ITicketRepository _ticketRepository;
        private readonly IExportHttpClient _exportHttpClient;

        public ExportService(ITicketRepository ticketRepository, IExportHttpClient exportHttpClient)
        {
            _ticketRepository = ticketRepository;
            _exportHttpClient = exportHttpClient;
        }

        public async Task ExportAsync(CancellationToken ct = default)
        {
            var exportRequest = await PrepareExportAsync();
            await _exportHttpClient.ExportAsync(exportRequest, ct);
        }

        private async Task<ExportTicketsRequest> PrepareExportAsync()
        {
            var tickets = await _ticketRepository.GetAllAsync();

            var exportTickets = tickets
                .Select(ticket => new ExportTicketDto
                {
                    Id = ticket.Id,

                    Priority = ticket.Priority,
                    EstimatedCost = ticket.EstimatedCost,
                    Rating = ticket.Rating,
                    ExternalCode = ticket.ExternalCode,
                    AttachmentCount = ticket.AttachmentCount,

                    Description = ticket.Description,
                    ContactEmail = ticket.ContactEmail,

                    CreatedAt = ticket.CreatedAt,
                    EstimatedDuration = ticket.EstimatedDuration,
                    StartDate = ticket.StartDate,
                    PlannedDate = ticket.PlannedDate,

                    IsActive = ticket.IsActive,

                    Status = ticket.Status,
                    Category = ticket.Category,

                    Tags = ticket.Tags,
                    AttachmentIds = ticket.AttachmentIds,
                    Metadata = ticket.Metadata,
                    AllowedIpAddresses = ticket.AllowedIpAddresses,

                    DivisionCode = ticket.DivisionCode
                })
                .ToList();

            return new ExportTicketsRequest
            {
                Tickets = exportTickets
            };
        }
    }
}
