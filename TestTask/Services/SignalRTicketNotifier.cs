using TestTask.Contracts.Events;
using TestTask.Services.Interfaces;
using Microsoft.AspNetCore.SignalR;
using TestTask.Hubs;

namespace TestTask.Services
{
    public class SignalRTicketNotifier : ITicketNotifier
    {
        private readonly IHubContext<TicketHub> _hubContext;

        public SignalRTicketNotifier(IHubContext<TicketHub> hubContext)
        {
            _hubContext = hubContext;
        }

        public Task NotifyAsync(TicketChangedEvent notification)
        {
            return _hubContext.Clients.All.SendAsync("TicketChanged", notification);
        }
    }
}
