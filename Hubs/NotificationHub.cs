using Microsoft.AspNetCore.SignalR;

namespace Real_Time_Chat_App.Hubs{


public class NotificationHub : Hub
{
    public async Task SendNotification(string userId, string message)
    {
        await Clients.User(userId).SendAsync("ReceiveNotification", message);
    }
}
}