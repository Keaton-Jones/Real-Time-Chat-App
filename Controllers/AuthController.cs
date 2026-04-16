using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using Real_Time_Chat_App.Data;
using Real_Time_Chat_App.Models;
using System.Text.RegularExpressions;

namespace Real_Time_Chat_App.Controllers;
public class AuthController : Controller
{
    private readonly AppDbContext _context;
    private readonly IPasswordHasher<Users> _passwordHasher;

    public AuthController(AppDbContext context, IPasswordHasher<Users> passwordHasher)
    {
        _context = context;
        _passwordHasher = passwordHasher;
    }

    [HttpGet]
    public IActionResult Login()
    {
        return View();
    }

    [HttpGet]
    public IActionResult Register()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Login(string username, string password)
    {
        // TODO: Implement login logic
        return RedirectToAction("Index", "Home");
    }

    [HttpPost]
    public IActionResult Register(string username, string email, string password)
    {
        // TODO: Implement register logic
        return RedirectToAction("Index", "Home");
    }

    [HttpGet]
    public IActionResult Logout()
    {
        // TODO: Implement logout logic
        return RedirectToAction("Index", "Home");
    }

    public bool IsValidEmail(string email)
    {
        return Regex.IsMatch(email, @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$");
    }

    public bool IsValidUsername(string username)
    {
        return Regex.IsMatch(username, @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$");
    }

    public bool IsValidPassword(string password)
    {
        return Regex.IsMatch(password, @"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&])[A-Za-z\d@$!%*?&]{8,}$");
    }

    public bool IsValidConfirmPassword(string password, string confirmPassword)
    {
        return password == confirmPassword;
    }

    public bool IsValidUser(string username, string email, string password, string confirmPassword)
    {
        return IsValidUsername(username) && IsValidEmail(email) && IsValidPassword(password) && IsValidConfirmPassword(password, confirmPassword);
    }

    public bool IsUserExists(string username, string email)
    {
        return _context.Users.Any(u => u.UserName == username || u.UserEmail == email);
    }

    public bool CreateUser(string username, string email, string password)
    {
        var user = new Users
        {
            UserId = Guid.NewGuid(),
            UserName = username,
            UserEmail = email,
            UserPassword = string.Empty,
        };
        user.UserPassword = _passwordHasher.HashPassword(user, password);
        _context.Users.Add(user);
        _context.SaveChanges();
        return true;
    }

    public bool LoginUser(string username, string password)
    {
        var user = _context.Users.FirstOrDefault(u => u.UserName == username || u.UserEmail == username);
        if (user == null)
        {
            return false;
        }

        var result = _passwordHasher.VerifyHashedPassword(user, user.UserPassword, password);
        if (result == PasswordVerificationResult.SuccessRehashNeeded)
        {
            user.UserPassword = _passwordHasher.HashPassword(user, password);
            user.UserUpdatedAt = DateTime.UtcNow;
            _context.SaveChanges();
        }

        return result != PasswordVerificationResult.Failed;
    }

    public bool LogoutUser()
    {
        return true;
    }

    public bool RememberUser(string username, string password)
    {
        return true;
        }

        public bool ForgetUser()
        {
            return true;
        }



}