using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Real_Time_Chat_App.Data;
using Real_Time_Chat_App.Models;

namespace Real_Time_Chat_App.Pages.Auth;

public class RegisterModel : PageModel
{
    private readonly AppDbContext _context;
    private readonly IPasswordHasher<Users> _passwordHasher;

    public RegisterModel(AppDbContext context, IPasswordHasher<Users> passwordHasher)
    {
        _context = context;
        _passwordHasher = passwordHasher;
    }

    [BindProperty]
    public RegisterInput Input { get; set; } = new();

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

        var normalizedEmail = Input.Email.Trim().ToLowerInvariant();
        var normalizedUsername = Input.Username.Trim();

        var emailExists = await _context.Users.AnyAsync(u => u.UserEmail == normalizedEmail);
        if (emailExists)
        {
            ModelState.AddModelError("Input.Email", "That email is already registered.");
        }

        var usernameExists = await _context.Users.AnyAsync(u => u.UserName == normalizedUsername);
        if (usernameExists)
        {
            ModelState.AddModelError("Input.Username", "That username is already taken.");
        }

        if (!ModelState.IsValid)
        {
            return Page();
        }

        var user = new Users
        {
            UserId = Guid.NewGuid(),
            UserName = normalizedUsername,
            UserEmail = normalizedEmail,
            UserPassword = string.Empty,
            UserCreatedAt = DateTime.UtcNow,
            UserUpdatedAt = DateTime.UtcNow
        };
        user.UserPassword = _passwordHasher.HashPassword(user, Input.Password);

        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = "Account created successfully. Please log in.";
        return RedirectToPage("/Auth/Login");
    }

    public sealed class RegisterInput
    {
        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Username is required.")]
        [StringLength(30, MinimumLength = 3, ErrorMessage = "Username must be between 3 and 30 characters.")]
        public string Username { get; set; } = string.Empty;

        [Required(ErrorMessage = "Password is required.")]
        [StringLength(100, MinimumLength = 8, ErrorMessage = "Password must be at least 8 characters.")]
        public string Password { get; set; } = string.Empty;

        [Required(ErrorMessage = "Confirm password is required.")]
        [Compare(nameof(Password), ErrorMessage = "Passwords do not match.")]
        public string ConfirmPassword { get; set; } = string.Empty;
    }
}
