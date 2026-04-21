using System.ComponentModel.DataAnnotations;
using Real_Time_Chat_App.Models;


public class Chats
{
    [Key]
    public Guid Id { get; set; }
    public Guid UserId { get; set; } = Guid.Empty;
    public Guid FriendId { get; set; } = Guid.Empty;
    public Users User { get; set; } = null!;
    public Users Friend { get; set; } = null!;
    public string Message { get; set; } = string.Empty;
    public DateTime Timestamp { get; set; }
}