using System.ComponentModel.DataAnnotations;

namespace Real_Time_Chat_App.Models;

public class Users
{
    public string UserName { get; set; }
    [Key]
    public Guid UserId { get; set; }
    public string UserEmail { get; set; }
    public string UserPassword { get; set; } = string.Empty;
    public string UserStatus { get; set; } = "active";
    public DateTime UserCreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UserUpdatedAt { get; set; } = DateTime.UtcNow;

    public static implicit operator Users?(string? v)
    {
        throw new NotImplementedException();
    }
}