using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Real_Time_Chat_App.Data;
using Real_Time_Chat_App.Models;
using System.Security.Claims;

public class RequestsModel : PageModel
{
    private readonly AppDbContext _context;
    public List<Friends> Friends { get; private set; } = [];
    public RequestsModel(AppDbContext context)
    {
        _context = context;
    }
    public async Task<IActionResult> OnGetAsync()
    {
        var currentUserIdValue = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!Guid.TryParse(currentUserIdValue, out var currentUserId))
        {
            return RedirectToPage("/Auth/Login");
        }

        Friends = await _context.Friends
            .Include(f => f.User)
            .Include(f => f.Friend)
            .Where(f => f.FriendUserId == currentUserId && f.Status == "Pending")
            .ToListAsync();

        return Page();
    }

    public async Task<IActionResult> OnPostAcceptAsync(Guid requestId)
    {
        return await UpdateRequestStatusAsync(requestId, "Accepted");
    }

    public async Task<IActionResult> OnPostRejectAsync(Guid requestId)
    {
        return await UpdateRequestStatusAsync(requestId, "Rejected");
    }

    private async Task<IActionResult> UpdateRequestStatusAsync(Guid requestId, string status)
    {
        var currentUserIdValue = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!Guid.TryParse(currentUserIdValue, out var currentUserId))
        {
            return RedirectToPage("/Auth/Login");
        }

        var request = await _context.Friends.FirstOrDefaultAsync(f =>
            f.Id == requestId &&
            f.FriendUserId == currentUserId &&
            f.Status == "Pending");

        if (request == null)
        {
            return NotFound();
        }

        request.Status = status;
        await _context.SaveChangesAsync();

        return RedirectToPage();
    }
}