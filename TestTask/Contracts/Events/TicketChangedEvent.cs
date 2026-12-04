namespace TestTask.Contracts.Events
{
    public class TicketChangedEvent
    {
        public Guid TicketId { get; set; }
        public TicketChangeType ChangeType { get; set; }
        public DateTimeOffset OccurredAt { get; set; }
    }
}
