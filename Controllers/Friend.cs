using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using Real_Time_Chat_App.Data;
using Real_Time_Chat_App.Models;

public class FriendController : Controller
{
    private readonly AppDbContext _context;
    public FriendController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public IActionResult Friend()
    {
        return View();
    }

    [HttpPost]
    public IActionResult AddFriend(string friendId)
    {
        var currentUserIdValue = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!Guid.TryParse(currentUserIdValue, out var currentUserId))
        {
            return Unauthorized();
        }

        if (!Guid.TryParse(friendId, out var friendUserId))
        {
            return BadRequest();
        }

        var friend = _context.Users.Find(friendUserId);
        if (friend == null)
        {
            return NotFound();
        }

        _context.Friends.Add(new Friends { UserId = currentUserId, FriendUserId = friendUserId, Status = "Pending" });
        _context.SaveChanges();
        return RedirectToAction("Requests");
    }

    [HttpGet]
    public IActionResult Requests()
    {
        return View();
    }

    [HttpPost]
    public IActionResult AcceptRequest(Guid requestId)
    {
        var request = _context.Friends.Find(requestId);
        if (request == null)
        {
            return NotFound();
        }
        request.Status = "Accepted";
        _context.SaveChanges();
        return View();
    }
    [HttpPost]
    public IActionResult RejectRequest(Guid requestId)
    {
        var request = _context.Friends.Find(requestId);
        if (request == null)
        {
            return NotFound();
        }
        request.Status = "Rejected";
        _context.SaveChanges();
        return View();
    }
}