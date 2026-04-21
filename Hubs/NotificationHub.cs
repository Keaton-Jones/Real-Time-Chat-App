using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Real_Time_Chat_App.Data;
using System.Security.Claims;

namespace Real_Time_Chat_App.Hubs{


public class NotificationHub : Hub
{
    private readonly AppDbContext _context;
    public NotificationHub(AppDbContext context)
    {
        _context = context;
    }
    public async Task SendMessage(Guid userId, string message)
    {
        if (!TryGetCurrentUserId(out Guid currentUserId)) return;
        if (currentUserId == userId) return;
        var chat = new Chats
        {
            Id = Guid.NewGuid(),
            UserId = currentUserId,
            FriendId = userId,
            Message = message,
            Timestamp = DateTime.UtcNow
        };
        _context.Chats.Add(chat);
        await _context.SaveChangesAsync();
        await Clients.User(userId.ToString()).SendAsync("ReceiveMessage", currentUserId, message);
    }

    public async Task ReceiveMessage(Guid userId, string message)
    {
        await Clients.User(userId.ToString()).SendAsync("ReceiveMessage", userId, message);

    }

    public async Task GetChats()
    {
        if (!TryGetCurrentUserId(out Guid currentUserId)) return;
        var chats = await _context.Chats
            .Where(c => c.UserId == currentUserId || c.FriendId == currentUserId)
            .OrderBy(c => c.Timestamp)
            .ToListAsync();
        await Clients.User(currentUserId.ToString()).SendAsync("GetChats", chats);
    }

    public async Task GetMessages(Guid userId)
    {
        if (!TryGetCurrentUserId(out Guid currentUserId)) return;
        var messages = await _context.Chats
            .Where(c => (c.UserId == currentUserId && c.FriendId == userId) || (c.UserId == userId && c.FriendId == currentUserId))
            .OrderBy(c => c.Timestamp)
            .ToListAsync();
        await Clients.User(currentUserId.ToString()).SendAsync("GetMessages", messages);
    }

    private bool TryGetCurrentUserId(out Guid currentUserId)
    {
        currentUserId = Guid.Empty;
        var claimValue = Context.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        return Guid.TryParse(claimValue, out currentUserId);
    }

}
}