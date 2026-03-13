using Microsoft.AspNetCore.SignalR;
using SIPSale.Application.Common.Interfaces;
using SIPSale.Insfrastructure.Hubs;

namespace SIPSale.Insfrastructure.Services;

public class BookingNotificationService : IBookingNotificationService
{
    private readonly IHubContext<BookingHub> _hubContext;

    public BookingNotificationService(IHubContext<BookingHub> hubContext)
    {
        _hubContext = hubContext;
    }

    public async Task SendNewBookingNotificationAsync(string message)
    {
        await _hubContext.Clients.All.SendAsync("ReceiveBookingNotification", message);
    }
}