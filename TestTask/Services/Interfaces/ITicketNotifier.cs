using TestTask.Contracts.Events;

namespace TestTask.Services.Interfaces
{
    public interface ITicketNotifier
    {
        Task NotifyAsync(TicketChangedEvent notification);
    }
}
