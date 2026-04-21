using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Real_Time_Chat_App.Data;
using Real_Time_Chat_App.Models;
using System.Security.Claims;

namespace Real_Time_Chat_App.Pages;

public class FriendModel : PageModel
{
    private readonly AppDbContext _context;
    [BindProperty]
    public string FriendId { get; set; } = string.Empty;

    public FriendModel(AppDbContext context)
    {
        _context = context;
    }

    public IActionResult OnGet()
    {
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        var currentUserIdValue = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!Guid.TryParse(currentUserIdValue, out var currentUserId))
        {
            ModelState.AddModelError(string.Empty, "You must be logged in to add friends.");
            return Page();
        }

        var friend = await _context.Users.FirstOrDefaultAsync(u => u.UserName == FriendId || u.UserEmail == FriendId);
        if (friend == null)
        {
            ModelState.AddModelError(string.Empty, "Friend not found");
            return Page();
        }

        if (friend.UserId == currentUserId)
        {
            ModelState.AddModelError(string.Empty, "You cannot add yourself.");
            return Page();
        }

        var exists = await _context.Friends.AnyAsync(f =>
            (f.UserId == currentUserId && f.FriendUserId == friend.UserId) ||
            (f.UserId == friend.UserId && f.FriendUserId == currentUserId));

        if (exists)
        {
            ModelState.AddModelError(string.Empty, "A friend request or friendship already exists.");
            return Page();
        }

        _context.Friends.Add(new Real_Time_Chat_App.Models.Friends
        {
            UserId = currentUserId,
            FriendUserId = friend.UserId,
            Status = "Pending"
        });
        await _context.SaveChangesAsync();
        return RedirectToPage("Requests");
    }
}

