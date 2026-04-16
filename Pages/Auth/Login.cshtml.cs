using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Real_Time_Chat_App.Data;
using Real_Time_Chat_App.Models;

namespace Real_Time_Chat_App.Pages.Auth;

public class LoginModel : PageModel
{
    private readonly AppDbContext _context;
    private readonly IPasswordHasher<Users> _passwordHasher;

    public LoginModel(AppDbContext context, IPasswordHasher<Users> passwordHasher)
    {
        _context = context;
        _passwordHasher = passwordHasher;
    }

    [BindProperty]
    public LoginInput Input { get; set; } = new();

    public IActionResult OnGet()
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return RedirectToPage("/Home/Chats");
        }

        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        var loginValue = Input.UsernameOrEmail.Trim();

        var user = await _context.Users.FirstOrDefaultAsync(u =>
            u.UserName == loginValue || u.UserEmail == loginValue);

        if (user is null)
        {
            ModelState.AddModelError(string.Empty, "Invalid username/email or password.");
            return Page();
        }

        var passwordCheck = _passwordHasher.VerifyHashedPassword(user, user.UserPassword, Input.Password);

        if (passwordCheck == PasswordVerificationResult.Failed)
        {
            // Allow old plaintext records during transition, then upgrade to hashed.
            if (user.UserPassword != Input.Password)
            {
                ModelState.AddModelError(string.Empty, "Invalid username/email or password.");

                return Page();
            }

            user.UserPassword = _passwordHasher.HashPassword(user, Input.Password);
            user.UserUpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
        }
        else if (passwordCheck == PasswordVerificationResult.SuccessRehashNeeded)
        {
            user.UserPassword = _passwordHasher.HashPassword(user, Input.Password);
            user.UserUpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
        }

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.UserId.ToString()),
            new(ClaimTypes.Name, user.UserName),
            new(ClaimTypes.Email, user.UserEmail)
        };
        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        var authProperties = new AuthenticationProperties
        {
            IsPersistent = Input.RememberMe
        };
        if (Input.RememberMe)
        {
            authProperties.ExpiresUtc = DateTimeOffset.UtcNow.AddDays(30);
        }
        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(identity),
            authProperties);

        return RedirectToPage("/Home/Chats");
    }

    public sealed class LoginInput
    {
        [Required(ErrorMessage = "Username or email is required.")]
        public string UsernameOrEmail { get; set; } = string.Empty;

        [Required(ErrorMessage = "Password is required.")]
        public string Password { get; set; } = string.Empty;

        public bool RememberMe { get; set; }
    }
}
