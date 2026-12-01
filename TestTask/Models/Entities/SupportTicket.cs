namespace TestTask.Models.Entities
{
    public class SupportTicket
    {
        public Guid Id { get; set; }

        public int Priority { get; set; } //приоритет 1 - 5
        public decimal EstimatedCost { get; set; } //оценочная стоимость
        public double? Rating { get; set; } //оценка обратной связи
        public long ExternalCode { get; set; }

        public string Description { get; set; }
        public string? ContactEmail { get; set; }

        public DateTimeOffset CreatedAt { get; set; }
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

        public byte AttachmentCount { get; set; }

        public char DivisionCode { get; set; } //код подразделения
    }

    public enum TicketStatus
    {
        New,
        InProgress,
        WaitingForResponse,
        Resolved,
        Closed
    }

    public enum TicketCategory
    {
        Software,
        Hardware,
        Network,
        Security,
        Other
    }
}
