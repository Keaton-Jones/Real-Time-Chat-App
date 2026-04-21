using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Real_Time_Chat_App.Data;
using System.Security.Claims;

namespace Real_Time_Chat_App.Pages.Home;

[Authorize]
public class ChatsModel : PageModel
{
    private readonly AppDbContext _context;

    public ChatsModel(AppDbContext context)
    {
        _context = context;
    }

    public List<SidebarFriend> SidebarFriends { get; private set; } = [];

    public async Task OnGetAsync()
    {
        var currentUserIdValue = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!Guid.TryParse(currentUserIdValue, out var currentUserId))
        {
            return;
        }

        var friends = await _context.Friends
            .Include(f => f.User)
            .Include(f => f.Friend)
            .Where(f =>
                f.Status == "Accepted" &&
                (f.UserId == currentUserId || f.FriendUserId == currentUserId))
            .ToListAsync();

        SidebarFriends = friends
            .Select(f =>
            {
                var otherUser = f.UserId == currentUserId ? f.Friend : f.User;
                return new SidebarFriend
                {
                    Id = otherUser.UserId,
                    Name = otherUser.UserName,
                    Status = "Friend"
                };
            })
            .DistinctBy(f => f.Id)
            .ToList();
    }

    public sealed class SidebarFriend
    {
        public Guid Id { get; init; }
        public string Name { get; init; } = string.Empty;
        public string Status { get; init; } = string.Empty;
    }
}