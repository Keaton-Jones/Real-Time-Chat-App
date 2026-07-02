using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Real_Time_Chat_App.Data;
using System.Security.Claims;

namespace Real_Time_Chat_App.Hubs{


public class NotificationHub : Hub
{
    private readonly AppDbContext _context;

    // Hub gets the DbContext via dependency injection so we can persist chats.
    public NotificationHub(AppDbContext context)
    {
        _context = context;
    }

    // Called by a client when sending a message to another user.
    public async Task SendMessage(Guid userId, string message)
    {
        // Resolve current logged-in user from cookie claims.
        if (!TryGetCurrentUserId(out Guid currentUserId)) return;

        // Ignore sending a message to self.
        if (currentUserId == userId) return;

        // Persist message in database so history can be loaded later.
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

        // Push live message to the recipient via SignalR user channel.
        await Clients.User(userId.ToString()).SendAsync("ReceiveMessage", currentUserId, message);
    }

    // Simple forwarder method (kept for compatibility if called from older clients).
    public async Task ReceiveMessage(Guid userId, string message)
    {
        await Clients.User(userId.ToString()).SendAsync("ReceiveMessage", userId, message);

    }

    // Returns all chat rows involving current user (for chat list previews).
    public async Task GetChats()
    {
        if (!TryGetCurrentUserId(out Guid currentUserId)) return;
        var chats = await _context.Chats
            .Where(c => c.UserId == currentUserId || c.FriendId == currentUserId)
            .OrderBy(c => c.Timestamp)
            .ToListAsync();
        await Clients.User(currentUserId.ToString()).SendAsync("GetChats", chats);
    }

    // Returns full conversation between current user and selected friend.
    public async Task GetMessages(Guid userId)
    {
        if (!TryGetCurrentUserId(out Guid currentUserId)) return;
        var messages = await _context.Chats
            .Where(c => (c.UserId == currentUserId && c.FriendId == userId) || (c.UserId == userId && c.FriendId == currentUserId))
            .OrderBy(c => c.Timestamp)
            .ToListAsync();
        await Clients.User(currentUserId.ToString()).SendAsync("GetMessages", messages);
    }

    // Helper to safely parse current user id from claims.
    private bool TryGetCurrentUserId(out Guid currentUserId)
    {
        currentUserId = Guid.Empty;
        var claimValue = Context.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        return Guid.TryParse(claimValue, out currentUserId);
    }

}
}