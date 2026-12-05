using TestTask.Models.Enums;

namespace TestTask.Contracts.Dtos
{
    public class ExportTicketDto
    {
        public Guid Id { get; set; }

        public byte Priority { get; set; } //приоритет 1 - 5
        public decimal EstimatedCost { get; set; } //оценочная стоимость
        public double? Rating { get; set; } //оценка обратной связи 1 - 5
        public long ExternalCode { get; set; }
        public int AttachmentCount { get; set; }

        public string Description { get; set; }
        public string? ContactEmail { get; set; }

        public DateTimeOffset CreatedAt { get; set; } //дата и время создания в бд
        public TimeSpan? EstimatedDuration { get; set; } //оценочная длительность
        public DateTime? StartDate { get; set; } //дата начала работы
        public DateOnly? PlannedDate { get; set; }

        public bool IsActive { get; set; }

        public TicketStatus Status { get; set; }
        public TicketCategory Category { get; set; }

        public List<string> Tags { get; set; }
        public List<Guid> AttachmentIds { get; set; }
        public Dictionary<string, string> Metadata { get; set; } //дополнительные данные
        public string[] AllowedIpAddresses { get; set; }

        public char DivisionCode { get; set; } //код подразделения
    }
}
